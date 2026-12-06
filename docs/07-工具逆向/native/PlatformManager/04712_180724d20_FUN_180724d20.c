
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180724d20(longlong param_1,undefined8 param_2,undefined8 param_3,ulonglong param_4,
                  undefined8 param_5)

{
  char cVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  undefined1 auStack_78 [32];
  ulonglong uStack_58;
  undefined8 *puStack_48;
  undefined8 uStack_40;
  undefined8 uStack_38;
  undefined8 auStack_30 [3];
  ulonglong uStack_18;
  ulonglong uStack_10;
  
  uStack_38 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_78;
  if (*(char *)(param_1 + 5) == '\0') {
    uStack_40 = *(undefined8 *)(param_1 + 0x18);
    puVar4 = *(undefined8 **)(param_1 + 0x20);
    cVar1 = *(char *)((longlong)puVar4[1] + 0x19);
    puStack_48 = puVar4;
    puVar2 = (undefined8 *)puVar4[1];
    while (cVar1 == '\0') {
      if ((ulonglong)puVar2[4] < param_4) {
        puVar3 = (undefined8 *)puVar2[2];
        puVar2 = puStack_48;
      }
      else {
        puVar3 = (undefined8 *)*puVar2;
      }
      puStack_48 = puVar2;
      puVar2 = puVar3;
      cVar1 = *(char *)((longlong)puVar3 + 0x19);
    }
    if ((puStack_48 == puVar4) || (param_4 < (ulonglong)puStack_48[4])) {
      puStack_48 = puVar4;
    }
    if (puStack_48 == puVar4) {
      puVar4 = &uStack_40;
    }
    else {
      puVar4 = puStack_48 + 5;
    }
    uStack_58 = param_4;
    puVar2 = (undefined8 *)
             (**(code **)(*(longlong *)*puVar4 + 0x58))
                       ((longlong *)*puVar4,auStack_30,param_2,param_3);
    puVar4 = puVar2 + 2;
    if (0xf < (ulonglong)puVar2[3]) {
      puVar2 = (undefined8 *)*puVar2;
    }
    FUN_180723fb0(param_5,puVar2,*puVar4);
  }
  else {
    puVar2 = (undefined8 *)FUN_180701630(auStack_30,*(undefined4 *)(param_4 + 0x38));
    puVar4 = puVar2 + 2;
    if (0xf < (ulonglong)puVar2[3]) {
      puVar2 = (undefined8 *)*puVar2;
    }
    FUN_180723fb0(param_5,puVar2,*puVar4);
  }
  if (0xf < uStack_18) {
    func_0x000180745cac(auStack_30[0]);
  }
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_78);
  return;
}

