import json
from pathlib import Path
import tempfile
import unittest

from coordinate import parse_reply, run_flow


def reply(status, requests=None):
    return {'status': status, 'message': 'test evidence', 'art_requests': requests or []}


class FlowTests(unittest.TestCase):
    def test_parse(self):
        value = reply('ready')
        self.assertEqual(parse_reply('log\n' + json.dumps(value)), value)
        with self.assertRaises(RuntimeError):
            parse_reply('missing response')

    def test_art_and_repair(self):
        responses = iter([reply('needs_art', ['icon']), reply('ready'), reply('ready'),
                          reply('fail'), reply('ready'), reply('pass'), reply('pass')])
        with tempfile.TemporaryDirectory() as directory:
            history = run_flow('task', lambda *_: next(responses), Path(directory), 1)
            self.assertEqual([entry['role'] for entry in history],
                             ['plan', 'art', 'dev', 'test', 'fix', 'test', 'review'])
            self.assertTrue((Path(directory) / 'handoffs.json').is_file())

    def test_blocked_stops(self):
        with tempfile.TemporaryDirectory() as directory:
            with self.assertRaisesRegex(RuntimeError, 'blocked'):
                run_flow('task', lambda *_: reply('blocked'), Path(directory), 2)

    def test_review_failure_limit(self):
        responses = iter([reply('ready'), reply('ready'), reply('pass'), reply('fail')])
        with tempfile.TemporaryDirectory() as directory:
            with self.assertRaisesRegex(RuntimeError, 'repair limit'):
                run_flow('task', lambda *_: next(responses), Path(directory), 0)


if __name__ == '__main__':
    unittest.main()
