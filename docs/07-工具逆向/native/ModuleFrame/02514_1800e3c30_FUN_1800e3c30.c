
/* WARNING: Removing unreachable block (ram,0x0001800e3e74) */
/* WARNING: Removing unreachable block (ram,0x0001800e3e80) */
/* WARNING: Removing unreachable block (ram,0x0001800e3e89) */
/* WARNING: Removing unreachable block (ram,0x0001800e3eae) */
/* WARNING: Removing unreachable block (ram,0x0001800e3eb8) */
/* WARNING: Removing unreachable block (ram,0x0001800e3ebe) */
/* WARNING: Removing unreachable block (ram,0x0001800e3ecb) */
/* WARNING: Removing unreachable block (ram,0x0001800e3e93) */
/* WARNING: Removing unreachable block (ram,0x0001800e3ea0) */
/* WARNING: Removing unreachable block (ram,0x0001800e3eac) */
/* WARNING: Removing unreachable block (ram,0x0001800e3ece) */
/* WARNING: Removing unreachable block (ram,0x0001800e3f54) */
/* WARNING: Removing unreachable block (ram,0x0001800e3f60) */
/* WARNING: Removing unreachable block (ram,0x0001800e3f69) */
/* WARNING: Removing unreachable block (ram,0x0001800e3f8e) */
/* WARNING: Removing unreachable block (ram,0x0001800e3f98) */
/* WARNING: Removing unreachable block (ram,0x0001800e3f9e) */
/* WARNING: Removing unreachable block (ram,0x0001800e3fab) */
/* WARNING: Removing unreachable block (ram,0x0001800e3f73) */
/* WARNING: Removing unreachable block (ram,0x0001800e3f80) */
/* WARNING: Removing unreachable block (ram,0x0001800e3f8c) */
/* WARNING: Removing unreachable block (ram,0x0001800e3fae) */

undefined8 FUN_1800e3c30(longlong param_1,undefined4 param_2,int param_3)

{
  int *piVar1;
  char cVar2;
  undefined8 *puVar3;
  longlong *plVar4;
  undefined8 *puVar5;
  longlong *plVar6;
  int iVar7;
  undefined8 **ppuVar8;
  undefined8 uVar9;
  undefined8 uVar10;
  longlong lVar11;
  undefined8 *puVar12;
  undefined8 *puVar13;
  undefined8 uVar14;
  undefined8 *local_res8;
  undefined4 local_res10 [2];
  int local_res18 [2];
  undefined8 *local_res20;
  void *local_108;
  undefined8 local_100;
  void *local_f8;
  undefined8 local_f0;
  longlong local_e8;
  longlong *local_e0;
  longlong local_d8;
  longlong *local_d0;
  longlong local_c8;
  undefined8 *local_c0 [2];
  undefined8 *local_b0 [2];
  undefined8 local_a0;
  undefined1 local_88 [8];
  undefined1 local_80 [8];
  undefined1 local_78 [16];
  undefined1 local_68 [16];
  undefined1 local_58 [24];
  
  local_a0 = 0xfffffffffffffffe;
  local_c8 = param_1 + 0x28;
  local_res10[0] = param_2;
  local_res18[0] = param_3;
  iVar7 = _Mtx_lock();
  if (iVar7 != 0) {
    std::_Throw_C_error(iVar7);
  }
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  FUN_180108f30(&DAT_1802b2890,&local_e8,local_res10[0]);
  if (local_e8 == 0) {
    uVar14 = 0xe0000316;
  }
  else {
    if ((DAT_1802b2888 & 1) == 0) {
      DAT_1802b2888 = DAT_1802b2888 | 1;
      FUN_180108350();
      atexit(thunk_FUN_180108610);
    }
    FUN_180108f30(&DAT_1802b2890,&local_d8,local_res18[0]);
    if (local_d8 == 0) {
      uVar14 = 0xe0000316;
    }
    else {
      puVar3 = *(undefined8 **)(param_1 + 0x18);
      cVar2 = *(char *)((longlong)puVar3[1] + 0x19);
      puVar5 = puVar3;
      puVar13 = (undefined8 *)puVar3[1];
      while (cVar2 == '\0') {
        if (*(int *)(puVar13 + 4) < local_res18[0]) {
          puVar12 = (undefined8 *)puVar13[2];
          puVar13 = puVar5;
        }
        else {
          puVar12 = (undefined8 *)*puVar13;
        }
        puVar5 = puVar13;
        puVar13 = puVar12;
        cVar2 = *(char *)((longlong)puVar12 + 0x19);
      }
      if ((puVar5 == puVar3) || (local_res18[0] < *(int *)(puVar5 + 4))) {
        local_res20 = puVar3;
        ppuVar8 = &local_res20;
      }
      else {
        local_res8 = puVar5;
        ppuVar8 = &local_res8;
      }
      uVar14 = 0;
      if (*ppuVar8 == puVar3) {
        local_f8 = (void *)0x0;
        local_f0 = 0;
        local_f8 = (void *)FUN_180079120(&local_f8);
        local_108 = (void *)0x0;
        local_100 = 0;
        local_108 = (void *)FUN_180079120(&local_108);
        uVar9 = FUN_1800e5090(local_c0,&local_108,&local_f8);
        uVar10 = FUN_1800e4900(param_1 + 0x18,local_res18);
        FUN_1800e4aa0(uVar10,uVar9);
        FUN_18006f0c0(local_b0,local_80,*local_b0[0],local_b0[0]);
        operator_delete(local_b0[0]);
        FUN_18006f0c0(local_c0,local_88,*local_c0[0],local_c0[0]);
        operator_delete(local_c0[0]);
        cVar2 = *(char *)((longlong)*(longlong **)((longlong)local_108 + 8) + 0x19);
        plVar6 = *(longlong **)((longlong)local_108 + 8);
        while (cVar2 == '\0') {
          FUN_18003c700(&local_108,plVar6[2]);
          plVar4 = (longlong *)*plVar6;
          operator_delete(plVar6);
          plVar6 = plVar4;
          cVar2 = *(char *)((longlong)plVar4 + 0x19);
        }
        *(void **)((longlong)local_108 + 8) = local_108;
        *(void **)local_108 = local_108;
        *(void **)((longlong)local_108 + 0x10) = local_108;
        local_100 = 0;
        operator_delete(local_108);
        cVar2 = *(char *)((longlong)*(longlong **)((longlong)local_f8 + 8) + 0x19);
        plVar6 = *(longlong **)((longlong)local_f8 + 8);
        while (cVar2 == '\0') {
          FUN_18003c700(&local_f8,plVar6[2]);
          plVar4 = (longlong *)*plVar6;
          operator_delete(plVar6);
          plVar6 = plVar4;
          cVar2 = *(char *)((longlong)plVar4 + 0x19);
        }
        *(void **)((longlong)local_f8 + 8) = local_f8;
        *(void **)local_f8 = local_f8;
        *(void **)((longlong)local_f8 + 0x10) = local_f8;
        local_f0 = 0;
        operator_delete(local_f8);
      }
      uVar9 = FUN_18009e380(param_1 + 8,local_res10);
      lVar11 = FUN_18007ca20(uVar9,local_res18);
      if (lVar11 == 0) {
        uVar9 = FUN_18009e380(param_1 + 8,local_res10);
        FUN_180071bb0(uVar9,local_78,0,local_res18,DAT_1802b2205);
        uVar9 = FUN_1800e4900(param_1 + 0x18,local_res18);
        FUN_180071bb0(uVar9,local_58,0,local_res10,DAT_1802b2205);
        lVar11 = FUN_1800e4900(param_1 + 0x18,local_res18);
        FUN_180071bb0(lVar11 + 0x10,local_68,0,local_res10,DAT_1802b2205);
      }
    }
    plVar6 = local_d0;
    if (local_d0 != (longlong *)0x0) {
      LOCK();
      plVar4 = local_d0 + 1;
      *(int *)plVar4 = (int)*plVar4 + -1;
      UNLOCK();
      if ((int)*plVar4 == 0) {
        (**(code **)*local_d0)(local_d0);
        LOCK();
        piVar1 = (int *)((longlong)plVar6 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          (**(code **)(*local_d0 + 8))();
        }
      }
    }
  }
  plVar6 = local_e0;
  if (local_e0 != (longlong *)0x0) {
    LOCK();
    plVar4 = local_e0 + 1;
    *(int *)plVar4 = (int)*plVar4 + -1;
    UNLOCK();
    if ((int)*plVar4 == 0) {
      (**(code **)*local_e0)(local_e0);
      LOCK();
      piVar1 = (int *)((longlong)plVar6 + 0xc);
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (*piVar1 == 0) {
        (**(code **)(*local_e0 + 8))();
      }
    }
  }
  iVar7 = _Mtx_unlock(local_c8);
  if (iVar7 != 0) {
    std::_Throw_C_error(iVar7);
  }
  return uVar14;
}

