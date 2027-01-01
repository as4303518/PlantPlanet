import unittest

from route import route, extract_message


class RouteTests(unittest.TestCase):
    def test_dynamic_handoffs(self):
        decisions = iter([
            {'action': 'dispatch', 'role': '企劃', 'instruction': '規劃'},
            {'action': 'dispatch', 'role': '程式', 'instruction': '實作'},
            {'action': 'dispatch', 'role': '測試', 'instruction': '驗證'},
            {'action': 'dispatch', 'role': '程式', 'instruction': '修正'},
            {'action': 'dispatch', 'role': '測試', 'instruction': '重測'},
            {'action': 'complete', 'evidence': '測試通過'},
        ])
        seen = []
        def call(role, prompt):
            seen.append(role)
            return next(decisions) if role == 'director' else {'status': 'done', 'report': '結果'}
        state = {'history': [], 'status': 'running'}
        route('任務', state, call, lambda: None, 10)
        self.assertEqual(state['status'], 'complete')
        self.assertEqual(seen.count('程式'), 2)

    def test_limit_pauses(self):
        def call(role, prompt):
            return ({'action': 'dispatch', 'role': '研究', 'instruction': '調查'}
                    if role == 'director' else {'status': 'done', 'report': '結果'})
        state = {'history': [], 'status': 'running'}
        route('任務', state, call, lambda: None, 1)
        self.assertEqual(state['status'], 'paused')

    def test_reject_unsubstantiated_completion(self):
        with self.assertRaises(RuntimeError):
            route('任務', {'history': []}, lambda *_: {'action': 'complete', 'evidence': '完成'}, lambda: None, 1)

    def test_extract(self):
        thread, reply = extract_message('{"type":"thread.started","thread_id":"abc"}\n'
                                        '{"type":"item.completed","item":{"type":"agent_message","text":"{\\"status\\":\\"done\\"}"}}')
        self.assertEqual(thread, 'abc')
        self.assertEqual(reply['status'], 'done')


if __name__ == '__main__':
    unittest.main()
