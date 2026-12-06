
void FUN_1806515d0(longlong param_1,undefined8 *param_2,undefined8 *param_3,undefined8 *param_4)

{
  longlong lVar1;
  
  lVar1 = param_1 + 0x218;
  if (lVar1 != 0) {
    EnterCriticalSection(lVar1);
  }
  if ((undefined8 *)(param_1 + 0x240) != param_2) {
    FUN_1805d2440((undefined8 *)(param_1 + 0x240),*(undefined8 *)*param_2,(undefined8 *)*param_2);
  }
  if ((undefined8 *)(param_1 + 0x250) != param_3) {
    FUN_1805d2440((undefined8 *)(param_1 + 0x250),*(undefined8 *)*param_3,(undefined8 *)*param_3);
  }
  if ((undefined8 *)(param_1 + 0x260) != param_4) {
    FUN_1805d2440((undefined8 *)(param_1 + 0x260),*(undefined8 *)*param_4,(undefined8 *)*param_4);
  }
  if (lVar1 != 0) {
    LeaveCriticalSection(lVar1);
  }
  return;
}

