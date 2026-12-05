
undefined8 FUN_180651750(longlong param_1,undefined8 *param_2,undefined8 param_3,undefined8 param_4)

{
  longlong lVar1;
  undefined8 *puVar2;
  undefined8 uVar3;
  
  uVar3 = 0xfffffffffffffffe;
  lVar1 = param_1 + 0x270;
  if (lVar1 != 0) {
    EnterCriticalSection(lVar1);
  }
  if ((undefined8 *)(param_1 + 0x298) != param_2) {
    FUN_1805d2440((undefined8 *)(param_1 + 0x298),*(undefined8 *)*param_2,(undefined8 *)*param_2,
                  param_4,uVar3);
  }
  if ((undefined8 *)(param_1 + 0x2a8) != param_2 + 2) {
    puVar2 = (undefined8 *)param_2[2];
    FUN_1805d2440((undefined8 *)(param_1 + 0x2a8),*puVar2,puVar2,param_4,uVar3);
  }
  if ((undefined8 *)(param_1 + 0x2b8) != param_2 + 4) {
    puVar2 = (undefined8 *)param_2[4];
    FUN_1805d2440((undefined8 *)(param_1 + 0x2b8),*puVar2,puVar2,param_4,uVar3);
  }
  if ((undefined8 *)(param_1 + 0x2c8) != param_2 + 6) {
    puVar2 = (undefined8 *)param_2[6];
    FUN_1805d2440((undefined8 *)(param_1 + 0x2c8),*puVar2,puVar2,param_4,uVar3);
  }
  if (lVar1 != 0) {
    LeaveCriticalSection(lVar1);
  }
  return 0;
}

