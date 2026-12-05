
void FUN_1801e2eb0(longlong *param_1,longlong *param_2,int param_3)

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
  undefined8 *local_res8;
  int local_res18 [2];
  undefined8 *local_50;
  undefined8 local_48;
  undefined8 uStack_40;
  undefined8 local_38;
  
  if (param_1 == param_2) {
    return;
  }
  puVar3 = (undefined8 *)*param_1;
  cVar2 = *(char *)((longlong)puVar3[1] + 0x19);
  local_res8 = puVar3;
  puVar8 = (undefined8 *)puVar3[1];
  while (cVar2 == '\0') {
    if (*(int *)(puVar8 + 4) < param_3) {
      puVar9 = (undefined8 *)puVar8[2];
      puVar8 = local_res8;
    }
    else {
      puVar9 = (undefined8 *)*puVar8;
    }
    local_res8 = puVar8;
    puVar8 = puVar9;
    cVar2 = *(char *)((longlong)puVar9 + 0x19);
  }
  if ((local_res8 == puVar3) || (param_3 < *(int *)(local_res8 + 4))) {
    local_res8 = puVar3;
  }
  puVar7 = local_res8;
  puVar8 = (undefined8 *)*param_2;
  cVar2 = *(char *)((longlong)puVar8[1] + 0x19);
  local_res8 = puVar8;
  puVar9 = (undefined8 *)puVar8[1];
  while (cVar2 == '\0') {
    if (*(int *)(puVar9 + 4) < param_3) {
      puVar11 = (undefined8 *)puVar9[2];
      puVar9 = local_res8;
    }
    else {
      puVar11 = (undefined8 *)*puVar9;
    }
    local_res8 = puVar9;
    puVar9 = puVar11;
    cVar2 = *(char *)((longlong)puVar11 + 0x19);
  }
  if ((local_res8 == puVar8) || (param_3 < *(int *)(local_res8 + 4))) {
    local_res8 = puVar8;
  }
  local_res18[0] = param_3;
  if (puVar7 == puVar3) {
    if (local_res8 == puVar8) {
      return;
    }
    if (puVar7 != puVar3) goto LAB_1801e2f87;
  }
  else {
LAB_1801e2f87:
    if (local_res8 != puVar8) {
      if (param_1[2] == param_2[2]) {
        uVar4 = puVar7[5];
        uVar5 = puVar7[6];
        uVar1 = puVar7[7];
        uVar6 = local_res8[6];
        puVar7[5] = local_res8[5];
        puVar7[6] = uVar6;
        puVar7[7] = local_res8[7];
        local_res8[5] = uVar4;
        local_res8[6] = uVar5;
        local_res8[7] = uVar1;
        return;
      }
      local_50 = (undefined8 *)0x0;
      local_48 = 0;
      local_50 = (undefined8 *)FUN_1801e3150(&local_50);
      uStack_40 = 0;
      puVar3 = local_res8 + 5;
      FUN_1801df050(&local_50,param_3,puVar3);
      puVar8 = (undefined8 *)local_50[1];
      local_res8 = local_50;
      if (*(char *)((longlong)local_50[1] + 0x19) == '\0') {
        do {
          if (*(int *)(puVar8 + 4) < param_3) {
            puVar9 = (undefined8 *)puVar8[2];
          }
          else {
            puVar9 = (undefined8 *)*puVar8;
            local_res8 = puVar8;
          }
          puVar8 = puVar9;
        } while (*(char *)((longlong)puVar9 + 0x19) == '\0');
        if ((local_res8 != local_50) && (*(int *)(local_res8 + 4) <= param_3)) goto LAB_1801e302b;
      }
      local_res8 = local_50;
LAB_1801e302b:
      FUN_1801ddce0(puVar3);
      FUN_1801df050(param_2,param_3,puVar7 + 5);
      FUN_1801ddce0(puVar7 + 5);
      FUN_1801df050(param_1,param_3,local_res8 + 5);
      FUN_1801dc8a0(&local_50);
      return;
    }
    if (puVar7 != puVar3) {
      if (local_res8 != puVar8) {
        return;
      }
      if (param_1[2] == param_2[2]) {
        local_50 = (undefined8 *)CONCAT44(local_50._4_4_,param_3);
        local_48 = puVar7[5];
        uStack_40 = puVar7[6];
        local_38 = puVar7[7];
        lVar10 = FUN_1801dc3c0(param_2,&local_50);
        FUN_1801dc6c0(param_2,&local_50,0,lVar10 + 0x20,lVar10);
        param_2 = param_1;
      }
      else {
        FUN_1801df050(param_2,param_3,puVar7 + 5);
        param_2 = param_1;
      }
      goto LAB_1801e3120;
    }
  }
  if (param_1[2] == param_2[2]) {
    local_50 = (undefined8 *)CONCAT44(local_50._4_4_,param_3);
    local_48 = local_res8[5];
    uStack_40 = local_res8[6];
    local_38 = local_res8[7];
    lVar10 = FUN_1801dc3c0(param_1,&local_50);
    FUN_1801dc6c0(param_1,&local_50,0,lVar10 + 0x20,lVar10);
  }
  else {
    FUN_1801df050(param_1,param_3,local_res8 + 5);
  }
LAB_1801e3120:
  FUN_1801dbb40(param_2,local_res18);
  return;
}

