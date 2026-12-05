
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 * FUN_180183080(longlong param_1,undefined8 *param_2,int param_3)

{
  longlong lVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  longlong lVar4;
  undefined8 *puVar5;
  undefined8 uVar6;
  undefined8 uVar7;
  ulonglong uVar8;
  undefined8 *puVar9;
  longlong *plVar10;
  undefined8 *puVar11;
  ulonglong uVar12;
  undefined1 auStack_d8 [32];
  longlong local_b8;
  undefined8 local_b0;
  undefined8 local_a8;
  int iStack_a0;
  undefined4 uStack_9c;
  ulonglong local_90;
  uint local_88;
  undefined4 uStack_84;
  int iStack_80;
  undefined4 uStack_7c;
  undefined8 *local_78;
  ulonglong local_70;
  undefined1 local_68;
  undefined7 uStack_67;
  undefined8 local_58;
  ulonglong local_50;
  ulonglong local_40;
  
  local_b0 = 0xfffffffffffffffe;
  local_40 = DAT_1802a6230 ^ (ulonglong)auStack_d8;
  uVar12 = (longlong)param_2 * 0xffff + (longlong)param_3;
  uVar8 = *(ulonglong *)(param_1 + 0x128) & uVar12;
  if (*(ulonglong *)(param_1 + 0x130) <= uVar8) {
    uVar8 = uVar8 + (-1 - (*(ulonglong *)(param_1 + 0x128) >> 1));
  }
  lVar1 = *(longlong *)(param_1 + 0x110);
  puVar5 = *(undefined8 **)(lVar1 + uVar8 * 0x10);
  puVar11 = *(undefined8 **)(param_1 + 0x100);
  while( true ) {
    puVar9 = puVar11;
    if (*(undefined8 **)(lVar1 + uVar8 * 0x10) != puVar11) {
      puVar9 = (undefined8 *)**(undefined8 **)(lVar1 + uVar8 * 0x10 + 8);
    }
    puVar2 = puVar11;
    if (puVar5 == puVar9) goto LAB_18018315c;
    if (((undefined8 *)puVar5[2] == param_2) && (*(int *)(puVar5 + 3) == param_3)) break;
    puVar5 = (undefined8 *)*puVar5;
  }
  if ((param_2 != (undefined8 *)puVar5[2]) ||
     (puVar2 = puVar5, local_a8 = puVar5, param_3 != *(int *)(puVar5 + 3))) {
    puVar2 = puVar11;
    local_a8 = puVar11;
  }
LAB_18018315c:
  if ((puVar2 == puVar11) || (puVar5 = (undefined8 *)puVar2[4], puVar5 == (undefined8 *)0x0)) {
    lVar1 = param_1 + 0x1c8;
    FUN_1801940b0(lVar1);
    puVar11 = (undefined8 *)(param_1 + 0x140);
    uVar8 = *(ulonglong *)(param_1 + 0x168) & uVar12;
    if (*(ulonglong *)(param_1 + 0x170) <= uVar8) {
      uVar8 = uVar8 + (-1 - (*(ulonglong *)(param_1 + 0x168) >> 1));
    }
    lVar4 = *(longlong *)(param_1 + 0x150);
    puVar5 = *(undefined8 **)(lVar4 + uVar8 * 0x10);
    puVar9 = (undefined8 *)*puVar11;
    while( true ) {
      puVar2 = puVar9;
      if (*(undefined8 **)(lVar4 + uVar8 * 0x10) != puVar9) {
        puVar2 = (undefined8 *)**(undefined8 **)(lVar4 + uVar8 * 0x10 + 8);
      }
      puVar3 = puVar9;
      if (puVar5 == puVar2) goto LAB_180183209;
      if (((undefined8 *)puVar5[2] == param_2) && (*(int *)(puVar5 + 3) == param_3)) break;
      puVar5 = (undefined8 *)*puVar5;
    }
    if ((param_2 != (undefined8 *)puVar5[2]) ||
       (puVar3 = puVar5, local_a8 = puVar5, param_3 != *(int *)(puVar5 + 3))) {
      puVar3 = puVar9;
      local_a8 = puVar9;
    }
LAB_180183209:
    if ((puVar3 == puVar9) || (puVar5 = (undefined8 *)puVar3[4], puVar5 == (undefined8 *)0x0)) {
      FUN_1801941b0(lVar1);
      local_b8 = lVar1;
      FUN_1801940b0(lVar1);
      uVar12 = *(ulonglong *)(param_1 + 0x168) & uVar12;
      if (*(ulonglong *)(param_1 + 0x170) <= uVar12) {
        uVar12 = uVar12 + (-1 - (*(ulonglong *)(param_1 + 0x168) >> 1));
      }
      lVar4 = *(longlong *)(param_1 + 0x150);
      puVar5 = *(undefined8 **)(lVar4 + uVar12 * 0x10);
      puVar9 = (undefined8 *)*puVar11;
      while( true ) {
        puVar2 = puVar9;
        if (*(undefined8 **)(lVar4 + uVar12 * 0x10) != puVar9) {
          puVar2 = (undefined8 *)**(undefined8 **)(lVar4 + uVar12 * 0x10 + 8);
        }
        puVar3 = puVar9;
        if (puVar5 == puVar2) goto LAB_1801832bc;
        if (((undefined8 *)puVar5[2] == param_2) && (*(int *)(puVar5 + 3) == param_3)) break;
        puVar5 = (undefined8 *)*puVar5;
      }
      if ((param_2 != (undefined8 *)puVar5[2]) ||
         (puVar3 = puVar5, local_a8 = puVar5, param_3 != *(int *)(puVar5 + 3))) {
        puVar3 = puVar9;
        local_a8 = puVar9;
      }
LAB_1801832bc:
      if ((puVar3 == puVar9) || (puVar5 = (undefined8 *)puVar3[4], puVar5 == (undefined8 *)0x0)) {
        plVar10 = (longlong *)*param_2;
        if (0xf < (ulonglong)plVar10[3]) {
          plVar10 = (longlong *)*plVar10;
        }
        FUN_1801d9ac0(&local_68,"UNKNOWN_ENUM_VALUE_%s_%d",plVar10,param_3);
        lVar4 = FUN_180191c90();
        uVar7 = *(undefined8 *)(lVar4 + 0x20);
        puVar5 = (undefined8 *)FUN_180177d50(uVar7,0x28);
        uVar6 = FUN_180177f80(uVar7,&local_68);
        *puVar5 = uVar6;
        uVar6 = FUN_180108270(&local_a8,param_2[1],&DAT_18021dc78);
        uVar6 = FUN_18016e480(&local_88,uVar6,&local_68);
        uVar7 = FUN_180177f80(uVar7,uVar6);
        puVar5[1] = uVar7;
        if (0xf < local_70) {
          operator_delete((void *)CONCAT44(uStack_84,local_88));
        }
        local_70 = 0xf;
        local_78 = (undefined8 *)0x0;
        local_88 = local_88 & 0xffffff00;
        if (0xf < local_90) {
          operator_delete(local_a8);
        }
        *(int *)(puVar5 + 2) = param_3;
        puVar5[3] = param_2;
        uVar7 = FUN_1801c6ea0();
        puVar5[4] = uVar7;
        local_a8._0_4_ = (uint)param_2;
        local_a8._4_4_ = (undefined4)((ulonglong)param_2 >> 0x20);
        local_88 = (uint)local_a8;
        uStack_84 = local_a8._4_4_;
        uStack_7c = uStack_9c;
        local_a8 = param_2;
        iStack_a0 = param_3;
        iStack_80 = param_3;
        local_78 = puVar5;
        FUN_1801717d0(puVar11,&local_a8,&local_88,DAT_1802b1584);
        if (0xf < local_50) {
          operator_delete((void *)CONCAT71(uStack_67,local_68));
        }
        local_50 = 0xf;
        local_58 = 0;
        local_68 = 0;
      }
      FUN_1801941b0(lVar1);
    }
    else {
      FUN_1801941b0(lVar1);
    }
  }
  return puVar5;
}

