
void FUN_180651690(longlong param_1,undefined8 *param_2,undefined8 param_3,undefined8 param_4)

{
  longlong lVar1;
  undefined8 *puVar2;
  undefined8 uVar3;
  
  uVar3 = 0xfffffffffffffffe;
  lVar1 = param_1 + 0x218;
  if (lVar1 != 0) {
    EnterCriticalSection(lVar1);
  }
  if (param_2 != (undefined8 *)(param_1 + 0x240)) {
    puVar2 = *(undefined8 **)(param_1 + 0x240);
    FUN_1805d2440(param_2,*puVar2,puVar2,param_4,uVar3);
  }
  if (param_2 + 2 != (undefined8 *)(param_1 + 0x250)) {
    puVar2 = *(undefined8 **)(param_1 + 0x250);
    FUN_1805d2440(param_2 + 2,*puVar2,puVar2,param_4,uVar3);
  }
  if (param_2 + 4 != (undefined8 *)(param_1 + 0x260)) {
    puVar2 = *(undefined8 **)(param_1 + 0x260);
    FUN_1805d2440(param_2 + 4,*puVar2,puVar2,param_4,uVar3);
  }
  if (lVar1 != 0) {
    LeaveCriticalSection(lVar1);
  }
  return;
}

