
undefined8 FUN_180006a50(longlong param_1,uint param_2,int *param_3)

{
  undefined4 uVar1;
  undefined4 *puVar2;
  undefined8 uVar3;
  uint uVar4;
  int iVar5;
  uint uVar6;
  undefined8 *puVar7;
  int aiStackX_20 [2];
  
  uVar4 = 0;
  uVar6 = 0;
  if (param_2 != 0) {
    puVar7 = (undefined8 *)(param_1 + 8);
    do {
      iVar5 = *(int *)(puVar7 + -1);
      uVar1 = *(undefined4 *)(puVar7 + 1);
      puVar2 = (undefined4 *)*puVar7;
      if (iVar5 == 0) break;
      if (iVar5 < 8) {
        if (iVar5 == 7) {
          uVar3 = FUN_18000681c(puVar2,uVar1,aiStackX_20);
          goto code_r0x000180006b8e;
        }
        if (iVar5 == 1) {
          uVar3 = func_0x000180006648(aiStackX_20);
          goto code_r0x000180006b8e;
        }
        if (iVar5 == 2) {
          uVar3 = FUN_18000673c(puVar2,aiStackX_20);
          goto code_r0x000180006b8e;
        }
        if (iVar5 == 3) {
          uVar3 = func_0x000180006bf8(*puVar2,aiStackX_20);
          goto code_r0x000180006b8e;
        }
        if (iVar5 == 4) {
          uVar3 = func_0x000180006608(uVar1,aiStackX_20);
          goto code_r0x000180006b8e;
        }
        if (iVar5 == 5) {
          uVar3 = func_0x000180006928(uVar1,aiStackX_20);
          goto code_r0x000180006b8e;
        }
        if (iVar5 != 6) {
          return 0x10;
        }
        uVar4 = uVar4 + 2;
      }
      else {
        if (iVar5 == 8) {
          uVar3 = FUN_1800066b8(puVar2,uVar1,aiStackX_20);
        }
        else if (iVar5 == 9) {
          uVar3 = FUN_1800069cc(puVar2,uVar1,aiStackX_20);
        }
        else if (iVar5 == 10) {
          uVar3 = FUN_180006c8c(puVar2,uVar1,aiStackX_20);
        }
        else if (iVar5 == 0xb) {
          uVar3 = func_0x000180006c3c(puVar2,aiStackX_20);
        }
        else {
          if (iVar5 < 0xd) {
            return 0x10;
          }
          if (0xf < iVar5) {
            return 0x10;
          }
          uVar3 = FUN_180006a50(puVar2,uVar1,aiStackX_20);
        }
code_r0x000180006b8e:
        if ((int)uVar3 != 0) {
          return uVar3;
        }
        uVar4 = uVar4 + aiStackX_20[0];
      }
      uVar6 = uVar6 + 1;
      puVar7 = puVar7 + 7;
    } while (uVar6 < param_2);
    if (0x7f < uVar4) {
      if (uVar4 < 0x100) {
        iVar5 = uVar4 + 3;
      }
      else if (uVar4 < 0x10000) {
        iVar5 = uVar4 + 4;
      }
      else {
        if (0xffffff < uVar4) {
          return 0x10;
        }
        iVar5 = uVar4 + 5;
      }
      goto code_r0x000180006be5;
    }
  }
  iVar5 = uVar4 + 2;
code_r0x000180006be5:
  *param_3 = iVar5;
  return 0;
}

