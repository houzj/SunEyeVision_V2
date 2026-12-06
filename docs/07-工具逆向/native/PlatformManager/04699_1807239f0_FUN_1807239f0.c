
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1807239f0(longlong param_1,undefined8 param_2,longlong *param_3,longlong param_4)

{
  int iVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  char cVar4;
  undefined8 uVar5;
  undefined1 auStack_98 [32];
  undefined8 *puStack_78;
  undefined8 *puStack_70;
  undefined8 uStack_68;
  undefined8 uStack_60;
  undefined1 uStack_58;
  undefined7 uStack_57;
  undefined8 uStack_48;
  ulonglong uStack_40;
  undefined8 auStack_38 [3];
  ulonglong uStack_20;
  ulonglong uStack_18;
  
  uStack_60 = 0xfffffffffffffffe;
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_98;
  iVar1 = *(int *)(param_4 + 0x28);
  while (iVar1 != 1) {
    cVar4 = FUN_180720e10(param_4,param_3);
    if (cVar4 == '\0') goto code_r0x000180723b5a;
    iVar1 = *(int *)(param_4 + 0x28);
  }
  if (((*(char *)(param_4 + 0xf9) == '\0') && (*(char *)(param_1 + 0x18) == '\0')) &&
     (cVar4 = (**(code **)(*param_3 + 0x38))(param_3), cVar4 == '\0')) {
    puStack_78 = (undefined8 *)0x0;
    puStack_70 = (undefined8 *)0x0;
    uStack_68 = 0;
    FUN_1806bb6e0(param_3,&puStack_78);
    uVar5 = FUN_1806b9cf0(auStack_38,&puStack_78,&UNK_1807e3124);
    uVar5 = FUN_180596dd0(&uStack_58,&UNK_180770940,uVar5);
    FUN_180726130(param_4,0xffffffff,0,uVar5);
    if (0xf < uStack_40) {
      func_0x000180745cac(CONCAT71(uStack_57,uStack_58));
    }
    uStack_40 = 0xf;
    uStack_48 = 0;
    uStack_58 = 0;
    if (0xf < uStack_20) {
      func_0x000180745cac(auStack_38[0]);
    }
    puVar3 = puStack_70;
    puVar2 = puStack_78;
    if (puStack_78 != (undefined8 *)0x0) {
      for (; puVar2 != puVar3; puVar2 = puVar2 + 4) {
        if (0xf < (ulonglong)puVar2[3]) {
          func_0x000180745cac(*puVar2);
        }
        puVar2[3] = 0xf;
        puVar2[2] = 0;
        *(undefined1 *)puVar2 = 0;
      }
      func_0x000180745cac(puStack_78);
    }
  }
code_r0x000180723b5a:
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_98);
  return;
}

