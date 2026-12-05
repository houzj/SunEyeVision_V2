
void FUN_180654d20(longlong param_1,undefined8 *param_2,undefined8 param_3,undefined8 param_4)

{
  longlong lVar1;
  undefined8 *puVar2;
  undefined8 uVar3;
  
  uVar3 = 0xfffffffffffffffe;
  FUN_18059fa80(param_2);
  lVar1 = param_1 + 0x178;
  if (lVar1 != 0) {
    EnterCriticalSection(lVar1);
  }
  if (param_2 != (undefined8 *)(param_1 + 0x168)) {
    puVar2 = *(undefined8 **)(param_1 + 0x168);
    FUN_180658210(param_2,*puVar2,puVar2,param_4,uVar3);
  }
  if (lVar1 != 0) {
    LeaveCriticalSection(lVar1);
  }
  return;
}

