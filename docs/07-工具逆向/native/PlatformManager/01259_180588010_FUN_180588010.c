
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180588010(undefined8 param_1,undefined8 *param_2,ulonglong param_3)

{
  ulonglong uVar1;
  uint uVar2;
  undefined2 *puVar3;
  ulonglong uVar4;
  undefined1 auStack_68 [32];
  undefined8 uStack_48;
  undefined1 uStack_38;
  undefined1 auStack_37 [2];
  undefined1 auStack_35 [13];
  ulonglong uStack_28;
  
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_68;
  uStack_38 = 0x25;
  puVar3 = (undefined2 *)auStack_37;
  if ((param_3 >> 0x20 & 8) != 0) {
    auStack_37[0] = 0x23;
    puVar3 = (undefined2 *)(auStack_37 + 1);
  }
  if (-1 < (int)param_3) {
    *puVar3 = 0x2a2e;
    puVar3 = puVar3 + 1;
  }
  *(undefined1 *)puVar3 = 0x4c;
  *(char *)((longlong)puVar3 + 1) = (char)(param_3 >> 0x28);
  *(undefined1 *)(puVar3 + 1) = 0;
code_r0x000180588080:
  do {
    if ((int)param_3 < 0) {
      uVar2 = FUN_180579f30(param_2[1],param_2[3],&uStack_38,param_1);
    }
    else {
      uStack_48 = param_1;
      uVar2 = FUN_180579f30(param_2[1],param_2[3],&uStack_38,param_3 & 0xffffffff);
    }
    if (-1 < (int)uVar2) goto code_r0x0001805880ba;
  } while (param_2[3] + 1 <= (ulonglong)param_2[3]);
  goto code_r0x0001805880cd;
code_r0x0001805880ba:
  uVar1 = param_2[3];
  if (uVar2 < uVar1) {
    uVar4 = (ulonglong)uVar2;
    if (uVar1 < uVar4) {
      (**(code **)*param_2)(param_2,uVar4);
    }
    param_2[2] = uVar4;
    FUN_180745b60(uStack_28 ^ (ulonglong)auStack_68);
    return;
  }
  if (uVar1 < uVar2 + 1) {
code_r0x0001805880cd:
    (**(code **)*param_2)(param_2);
  }
  goto code_r0x000180588080;
}

