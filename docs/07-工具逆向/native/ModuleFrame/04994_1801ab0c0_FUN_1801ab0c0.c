
longlong * FUN_1801ab0c0(longlong param_1,longlong *param_2,ulonglong param_3,longlong param_4)

{
  longlong *plVar1;
  ulonglong *puVar2;
  longlong lVar3;
  longlong lVar4;
  undefined4 *puVar5;
  ulonglong uVar6;
  ulonglong *puVar7;
  undefined4 uVar8;
  undefined4 local_70;
  undefined4 uStack_6c;
  undefined4 uStack_68;
  undefined4 uStack_64;
  undefined4 local_60;
  undefined4 uStack_5c;
  undefined4 uStack_58;
  undefined4 uStack_54;
  undefined4 local_40;
  undefined4 uStack_3c;
  undefined4 uStack_38;
  undefined4 uStack_34;
  
  uVar6 = 0;
  uVar8 = 0;
  lVar3 = *(longlong *)(*(longlong *)(param_1 + 0x20) + param_3 * 8);
  if (lVar3 == 0) {
    *(undefined8 *)(param_4 + 0x18) = 0;
    local_70 = (undefined4)param_4;
    uStack_6c = (undefined4)((ulonglong)param_4 >> 0x20);
    uStack_68 = (undefined4)param_1;
    uStack_64 = (undefined4)((ulonglong)param_1 >> 0x20);
    local_60 = (undefined4)param_3;
    uStack_5c = (undefined4)(param_3 >> 0x20);
    uStack_58 = 0;
    uStack_54 = 0;
    *(longlong *)(*(longlong *)(param_1 + 0x20) + param_3 * 8) = param_4;
  }
  else {
    lVar4 = lVar3;
    if (lVar3 == *(longlong *)(*(longlong *)(param_1 + 0x20) + (param_3 ^ 1) * 8)) {
      FUN_1801ab1e0(param_1,param_2,param_3,param_4,0);
      return param_2;
    }
    do {
      plVar1 = (longlong *)(lVar4 + 0x18);
      uVar6 = uVar6 + 1;
      lVar4 = *plVar1;
    } while (*plVar1 != 0);
    if (uVar6 < 8) {
      *(longlong *)(param_4 + 0x18) = lVar3;
      *(longlong *)(*(longlong *)(param_1 + 0x20) + param_3 * 8) = param_4;
      *param_2 = param_4;
      param_2[1] = param_1;
      param_2[2] = param_3;
      param_2[3] = 0;
      return param_2;
    }
    FUN_1801acbf0(param_1,param_3);
    puVar5 = (undefined4 *)FUN_1801ab1e0(param_1,&local_70,param_3,param_4,uVar8);
    local_70 = *puVar5;
    uStack_6c = puVar5[1];
    uStack_68 = puVar5[2];
    uStack_64 = puVar5[3];
    local_60 = puVar5[4];
    uStack_5c = puVar5[5];
    uStack_58 = puVar5[6];
    uStack_54 = puVar5[7];
  }
  puVar2 = (ulonglong *)(param_1 + 0x18);
  local_40 = local_60;
  uStack_3c = uStack_5c;
  uStack_38 = uStack_58;
  uStack_34 = uStack_54;
  puVar7 = (ulonglong *)&local_40;
  if (*puVar2 <= CONCAT44(uStack_5c,local_60)) {
    puVar7 = puVar2;
  }
  *puVar2 = *puVar7;
  *(undefined4 *)param_2 = local_70;
  *(undefined4 *)((longlong)param_2 + 4) = uStack_6c;
  *(undefined4 *)(param_2 + 1) = uStack_68;
  *(undefined4 *)((longlong)param_2 + 0xc) = uStack_64;
  *(undefined4 *)(param_2 + 2) = local_60;
  *(undefined4 *)((longlong)param_2 + 0x14) = uStack_5c;
  *(undefined4 *)(param_2 + 3) = uStack_58;
  *(undefined4 *)((longlong)param_2 + 0x1c) = uStack_54;
  return param_2;
}

