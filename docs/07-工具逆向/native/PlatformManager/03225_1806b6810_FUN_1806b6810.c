
undefined8 FUN_1806b6810(longlong param_1)

{
  longlong lVar1;
  undefined8 uVar2;
  undefined8 *puVar3;
  
  lVar1 = param_1 + 0x20;
  if (lVar1 != 0) {
    EnterCriticalSection(lVar1);
  }
  if (*(longlong *)(param_1 + 8) == 0) {
    puVar3 = (undefined8 *)FUN_180746068(0x30,0x180878bb9);
    if (puVar3 == (undefined8 *)0x0) {
      puVar3 = (undefined8 *)0x0;
    }
    else {
      *puVar3 = &UNK_1807c5fa0;
      puVar3[1] = 0;
      puVar3[3] = 0;
      puVar3[4] = 0;
      puVar3[5] = 0;
      puVar3[2] = 0;
    }
    *(undefined8 **)(param_1 + 8) = puVar3;
  }
  uVar2 = *(undefined8 *)(param_1 + 8);
  if (lVar1 != 0) {
    LeaveCriticalSection(lVar1);
  }
  return uVar2;
}

