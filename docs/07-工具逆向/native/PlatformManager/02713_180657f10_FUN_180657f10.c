
void FUN_180657f10(longlong param_1,undefined8 *param_2)

{
  longlong lVar1;
  undefined8 *puVar2;
  undefined8 uVar3;
  
  lVar1 = param_1 + 0x1d8;
  if (lVar1 != 0) {
    EnterCriticalSection(lVar1);
  }
  puVar2 = (undefined8 *)(param_1 + 0x200);
  if (puVar2 != param_2) {
    uVar3 = *puVar2;
    *puVar2 = *param_2;
    *param_2 = uVar3;
    uVar3 = *(undefined8 *)(param_1 + 0x208);
    *(undefined8 *)(param_1 + 0x208) = param_2[1];
    param_2[1] = uVar3;
  }
  if (lVar1 != 0) {
    LeaveCriticalSection(lVar1);
  }
  return;
}

