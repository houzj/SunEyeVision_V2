
void FUN_180735110(longlong *param_1,longlong *param_2,int param_3)

{
  undefined8 uVar1;
  char cVar2;
  undefined8 *puVar3;
  undefined8 uVar4;
  undefined8 uVar5;
  undefined8 uVar6;
  undefined8 *puVar7;
  undefined8 *puVar8;
  undefined8 *puVar9;
  longlong lVar10;
  undefined8 *puVar11;
  undefined8 *puStackX_8;
  int aiStackX_18 [2];
  undefined8 *puStack_50;
  undefined8 uStack_48;
  undefined8 uStack_40;
  undefined8 uStack_38;
  
  if (param_1 == param_2) {
    return;
  }
  puVar3 = (undefined8 *)*param_1;
  cVar2 = *(char *)((longlong)puVar3[1] + 0x19);
  puStackX_8 = puVar3;
  puVar8 = (undefined8 *)puVar3[1];
  while (cVar2 == '\0') {
    if (*(int *)(puVar8 + 4) < param_3) {
      puVar9 = (undefined8 *)puVar8[2];
      puVar8 = puStackX_8;
    }
    else {
      puVar9 = (undefined8 *)*puVar8;
    }
    puStackX_8 = puVar8;
    puVar8 = puVar9;
    cVar2 = *(char *)((longlong)puVar9 + 0x19);
  }
  if ((puStackX_8 == puVar3) || (param_3 < *(int *)(puStackX_8 + 4))) {
    puStackX_8 = puVar3;
  }
  puVar7 = puStackX_8;
  puVar8 = (undefined8 *)*param_2;
  cVar2 = *(char *)((longlong)puVar8[1] + 0x19);
  puStackX_8 = puVar8;
  puVar9 = (undefined8 *)puVar8[1];
  while (cVar2 == '\0') {
    if (*(int *)(puVar9 + 4) < param_3) {
      puVar11 = (undefined8 *)puVar9[2];
      puVar9 = puStackX_8;
    }
    else {
      puVar11 = (undefined8 *)*puVar9;
    }
    puStackX_8 = puVar9;
    puVar9 = puVar11;
    cVar2 = *(char *)((longlong)puVar11 + 0x19);
  }
  if ((puStackX_8 == puVar8) || (param_3 < *(int *)(puStackX_8 + 4))) {
    puStackX_8 = puVar8;
  }
  aiStackX_18[0] = param_3;
  if (puVar7 == puVar3) {
    if (puStackX_8 == puVar8) {
      return;
    }
    if (puVar7 != puVar3) goto code_r0x0001807351e7;
  }
  else {
code_r0x0001807351e7:
    if (puStackX_8 != puVar8) {
      if (param_1[2] == param_2[2]) {
        uVar4 = puVar7[5];
        uVar5 = puVar7[6];
        uVar1 = puVar7[7];
        uVar6 = puStackX_8[6];
        puVar7[5] = puStackX_8[5];
        puVar7[6] = uVar6;
        puVar7[7] = puStackX_8[7];
        puStackX_8[5] = uVar4;
        puStackX_8[6] = uVar5;
        puStackX_8[7] = uVar1;
        return;
      }
      puStack_50 = (undefined8 *)0x0;
      uStack_48 = 0;
      puStack_50 = (undefined8 *)FUN_1807353b0(&puStack_50);
      uStack_40 = 0;
      puVar3 = puStackX_8 + 5;
      FUN_1807312b0(&puStack_50,param_3,puVar3);
      puVar8 = (undefined8 *)puStack_50[1];
      puStackX_8 = puStack_50;
      if (*(char *)((longlong)puStack_50[1] + 0x19) == '\0') {
        do {
          if (*(int *)(puVar8 + 4) < param_3) {
            puVar9 = (undefined8 *)puVar8[2];
          }
          else {
            puVar9 = (undefined8 *)*puVar8;
            puStackX_8 = puVar8;
          }
          puVar8 = puVar9;
        } while (*(char *)((longlong)puVar9 + 0x19) == '\0');
        if ((puStackX_8 != puStack_50) && (*(int *)(puStackX_8 + 4) <= param_3))
        goto code_r0x00018073528b;
      }
      puStackX_8 = puStack_50;
code_r0x00018073528b:
      FUN_18072ff40(puVar3);
      FUN_1807312b0(param_2,param_3,puVar7 + 5);
      FUN_18072ff40(puVar7 + 5);
      FUN_1807312b0(param_1,param_3,puStackX_8 + 5);
      FUN_18072eaa0(&puStack_50);
      return;
    }
    if (puVar7 != puVar3) {
      if (puStackX_8 != puVar8) {
        return;
      }
      if (param_1[2] == param_2[2]) {
        puStack_50 = (undefined8 *)CONCAT44(puStack_50._4_4_,param_3);
        uStack_48 = puVar7[5];
        uStack_40 = puVar7[6];
        uStack_38 = puVar7[7];
        lVar10 = FUN_18072e5c0(param_2,&puStack_50);
        FUN_18072e8c0(param_2,&puStack_50,0,lVar10 + 0x20,lVar10);
        param_2 = param_1;
      }
      else {
        FUN_1807312b0(param_2,param_3,puVar7 + 5);
        param_2 = param_1;
      }
      goto code_r0x000180735380;
    }
  }
  if (param_1[2] == param_2[2]) {
    puStack_50 = (undefined8 *)CONCAT44(puStack_50._4_4_,param_3);
    uStack_48 = puStackX_8[5];
    uStack_40 = puStackX_8[6];
    uStack_38 = puStackX_8[7];
    lVar10 = FUN_18072e5c0(param_1,&puStack_50);
    FUN_18072e8c0(param_1,&puStack_50,0,lVar10 + 0x20,lVar10);
  }
  else {
    FUN_1807312b0(param_1,param_3,puStackX_8 + 5);
  }
code_r0x000180735380:
  FUN_18072dd40(param_2,aiStackX_18);
  return;
}

