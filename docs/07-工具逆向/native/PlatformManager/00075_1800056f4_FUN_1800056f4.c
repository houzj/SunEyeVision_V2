
undefined8 FUN_1800056f4(longlong param_1,uint param_2,char *param_3,uint *param_4,int param_5)

{
  int iVar1;
  undefined4 uVar2;
  undefined4 *puVar3;
  undefined8 uVar4;
  ulonglong uVar5;
  uint uVar6;
  uint uVar7;
  undefined8 *puVar8;
  uint uStack_28;
  uint uStack_24;
  uint uStack_20;
  
  uVar6 = 0;
  uStack_20 = 0;
  if (param_2 != 0) {
    puVar8 = (undefined8 *)(param_1 + 8);
    do {
      iVar1 = *(int *)(puVar8 + -1);
      uVar2 = *(undefined4 *)(puVar8 + 1);
      puVar3 = (undefined4 *)*puVar8;
      if (iVar1 == 0) break;
      if (iVar1 < 8) {
        if (iVar1 == 7) {
          uVar4 = FUN_18000681c(puVar3,uVar2,&uStack_28);
          goto code_r0x000180005847;
        }
        if (iVar1 == 1) {
          uVar4 = func_0x000180006648(&uStack_28);
          goto code_r0x000180005847;
        }
        if (iVar1 == 2) {
          uVar4 = FUN_18000673c(puVar3,&uStack_28);
          goto code_r0x000180005847;
        }
        if (iVar1 == 3) {
          uVar4 = func_0x000180006bf8(*puVar3,&uStack_28);
          goto code_r0x000180005847;
        }
        if (iVar1 == 4) {
          uVar4 = func_0x000180006608(uVar2,&uStack_28);
          goto code_r0x000180005847;
        }
        if (iVar1 == 5) {
          uVar4 = func_0x000180006928(uVar2,&uStack_28);
          goto code_r0x000180005847;
        }
        if (iVar1 != 6) {
          return 0x10;
        }
        uVar6 = uVar6 + 2;
      }
      else {
        if (iVar1 == 8) {
          uVar4 = FUN_1800066b8(puVar3,uVar2,&uStack_28);
        }
        else if (iVar1 == 9) {
          uVar4 = FUN_1800069cc(puVar3,uVar2,&uStack_28);
        }
        else if (iVar1 == 10) {
          uVar4 = FUN_180006c8c(puVar3,uVar2,&uStack_28);
        }
        else if (iVar1 == 0xb) {
          uVar4 = func_0x000180006c3c(puVar3,&uStack_28);
        }
        else {
          if (iVar1 < 0xd) {
            return 0x10;
          }
          if (0xf < iVar1) {
            return 0x10;
          }
          uVar4 = FUN_180006a50(puVar3,uVar2,&uStack_28);
        }
code_r0x000180005847:
        if ((int)uVar4 != 0) {
          return uVar4;
        }
        uVar6 = uVar6 + uStack_28;
      }
      puVar8 = puVar8 + 7;
      uStack_20 = uStack_20 + 1;
    } while (uStack_20 < param_2);
  }
  if (uVar6 < 0x80) {
    uVar7 = uVar6 + 2;
  }
  else if (uVar6 < 0x100) {
    uVar7 = uVar6 + 3;
  }
  else if (uVar6 < 0x10000) {
    uVar7 = uVar6 + 4;
  }
  else {
    if (0xffffff < uVar6) {
      return 0x10;
    }
    uVar7 = uVar6 + 5;
  }
  if (*param_4 < uVar7) {
    *param_4 = uVar7;
    return 6;
  }
  *param_3 = (param_5 != 0xd) + '0';
  uVar7 = 1;
  uVar5 = 1;
  uStack_28 = 1;
  if (uVar6 < 0x80) {
    param_3[1] = (char)uVar6;
    uStack_28 = uVar7;
  }
  else {
    if (uVar6 < 0x100) {
      param_3[1] = -0x7f;
      uStack_28 = uVar7;
    }
    else {
      if (uVar6 < 0x10000) {
        param_3[1] = -0x7e;
        uStack_28 = uVar7;
      }
      else {
        if (0xffffff < uVar6) goto code_r0x000180005954;
        param_3[1] = -0x7d;
        uStack_28 = 2;
        param_3[2] = (char)(uVar6 >> 0x10);
      }
      uStack_28 = uStack_28 + 1;
      param_3[uStack_28] = (char)(uVar6 >> 8);
    }
    uStack_28 = uStack_28 + 1;
    param_3[uStack_28] = (char)uVar6;
  }
  uStack_28 = uStack_28 + 1;
  uVar5 = (ulonglong)uStack_28;
code_r0x000180005954:
  *param_4 = *param_4 - (int)uVar5;
  uVar6 = 0;
  if (param_2 != 0) {
    puVar8 = (undefined8 *)(param_1 + 8);
    do {
      iVar1 = *(int *)(puVar8 + -1);
      uVar2 = *(undefined4 *)(puVar8 + 1);
      puVar3 = (undefined4 *)*puVar8;
      if (iVar1 == 0) break;
      if (iVar1 < 9) {
        if (iVar1 == 8) {
          uStack_24 = *param_4;
          uVar4 = FUN_180004fa4(puVar3,uVar2,param_3 + uVar5,&uStack_24);
          goto code_r0x000180005b65;
        }
        if (iVar1 == 1) {
          uStack_24 = *param_4;
          uVar4 = func_0x000180004f80(*puVar3,param_3 + uVar5,&uStack_24);
          goto code_r0x000180005b65;
        }
        if (iVar1 == 2) {
          uStack_24 = *param_4;
          uVar4 = FUN_1800050a8(puVar3,param_3 + uVar5,&uStack_24);
          goto code_r0x000180005b65;
        }
        if (iVar1 == 3) {
          uStack_24 = *param_4;
          uVar4 = FUN_18000607c(*puVar3,param_3 + uVar5,&uStack_24);
          goto code_r0x000180005b65;
        }
        if (iVar1 == 4) {
          uStack_24 = *param_4;
          uVar4 = FUN_180004e48(puVar3,uVar2,param_3 + uVar5,&uStack_24);
          goto code_r0x000180005b65;
        }
        if (iVar1 == 5) {
          uStack_24 = *param_4;
          uVar4 = FUN_1800054fc(puVar3,uVar2,param_3 + uVar5,&uStack_24);
          goto code_r0x000180005b65;
        }
        if (iVar1 != 6) {
          if (iVar1 != 7) {
            return 0x10;
          }
          uStack_24 = *param_4;
          uVar4 = FUN_180005308(puVar3,uVar2,param_3 + uVar5,&uStack_24);
          goto code_r0x000180005b65;
        }
        param_3[uVar5] = '\x05';
        param_3[uStack_28 + 1] = '\0';
        uStack_28 = uStack_28 + 2;
        *param_4 = *param_4 - 2;
      }
      else {
        if (iVar1 == 9) {
          uStack_24 = *param_4;
          uVar4 = FUN_1800055f0(puVar3,uVar2,param_3 + uVar5,&uStack_24);
        }
        else if (iVar1 == 10) {
          uStack_24 = *param_4;
          uVar4 = FUN_180006478(puVar3,uVar2,param_3 + uVar5,&uStack_24);
        }
        else if (iVar1 == 0xb) {
          uStack_24 = *param_4;
          uVar4 = FUN_180006154(puVar3,param_3 + uVar5,&uStack_24);
        }
        else if (iVar1 == 0xd) {
          uStack_24 = *param_4;
          uVar4 = FUN_1800056f4(puVar3,uVar2,param_3 + uVar5,&uStack_24,0xd);
        }
        else if (iVar1 == 0xe) {
          uStack_24 = *param_4;
          uVar4 = FUN_180005d74(puVar3,uVar2,param_3 + uVar5,&uStack_24);
        }
        else {
          if (iVar1 != 0xf) {
            return 0x10;
          }
          uStack_24 = *param_4;
          uVar4 = FUN_180005ec0(puVar3,uVar2,param_3 + uVar5,&uStack_24);
        }
code_r0x000180005b65:
        if ((int)uVar4 != 0) {
          return uVar4;
        }
        uStack_28 = uStack_28 + uStack_24;
        *param_4 = *param_4 - uStack_24;
      }
      uVar5 = (ulonglong)uStack_28;
      uVar6 = uVar6 + 1;
      puVar8 = puVar8 + 7;
    } while (uVar6 < param_2);
  }
  *param_4 = (uint)uVar5;
  return 0;
}

