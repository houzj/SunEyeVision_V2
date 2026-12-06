
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

ulonglong FUN_180108fc0(longlong param_1,int param_2)

{
  undefined4 uVar1;
  longlong lVar2;
  longlong *plVar3;
  char cVar4;
  int iVar5;
  uint uVar6;
  undefined8 *puVar7;
  longlong *plVar8;
  undefined8 uVar9;
  undefined8 **ppuVar10;
  undefined8 *puVar11;
  undefined8 *puVar12;
  ulonglong uVar13;
  undefined1 *puVar14;
  longlong *plVar15;
  longlong *plVar16;
  undefined8 *puVar17;
  ulonglong uVar18;
  undefined1 auStack_108 [32];
  longlong local_e8;
  undefined4 local_e0;
  undefined1 *local_d8;
  int local_c8 [2];
  undefined4 local_c0 [2];
  ulonglong local_b8;
  undefined4 local_b0 [2];
  int local_a8;
  undefined8 *local_a0;
  undefined8 *local_98;
  undefined8 *local_90;
  int *local_88;
  undefined8 *local_80;
  undefined8 local_78;
  undefined1 local_70 [8];
  undefined1 local_68;
  undefined7 uStack_67;
  undefined8 local_58;
  ulonglong local_50;
  ulonglong local_48;
  
  local_78 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_108;
  uVar18 = param_1 + 0x138;
  local_c8[0] = param_2;
  local_b8 = uVar18;
  iVar5 = _Mtx_lock(uVar18);
  if (iVar5 != 0) {
    std::_Throw_C_error(iVar5);
  }
  cVar4 = FUN_180108eb0(param_1,local_c8[0]);
  if (cVar4 == '\0') {
    local_b8 = CONCAT44(local_b8._4_4_,0xe0000316);
    uVar13 = local_b8;
  }
  else {
    puVar7 = (undefined8 *)FUN_1800854d0(param_1,local_c8);
    cVar4 = FUN_1800dd590(*puVar7);
    if (cVar4 == '\0') {
      puVar7 = (undefined8 *)FUN_1800854d0(param_1,local_c8);
      FUN_1800dce70(*puVar7);
      plVar8 = (longlong *)FUN_18009e380(param_1 + 0x10,local_c8);
      plVar16 = *(longlong **)*plVar8;
      if (plVar16 != (longlong *)*plVar8) {
        do {
          local_50 = 0xf;
          local_58 = 0;
          local_68 = 0;
          if ((DAT_1802b2888 & 1) == 0) {
            DAT_1802b2888 = DAT_1802b2888 | 1;
            FUN_180108350();
            atexit(thunk_FUN_180108610);
          }
          FUN_180119690(&DAT_1802b2890,*(undefined4 *)((longlong)plVar16 + 0x1c),&local_68);
          cVar4 = FUN_18001dbc0(2);
          if (cVar4 != '\0') {
            puVar14 = &local_68;
            if (0xf < local_50) {
              puVar14 = (undefined1 *)CONCAT71(uStack_67,local_68);
            }
            uVar9 = FUN_18001db50();
            local_e0 = *(undefined4 *)((longlong)plVar16 + 0x1c);
            local_e8 = CONCAT44(local_e8._4_4_,0x8f);
            local_d8 = puVar14;
            FUN_180015b40(uVar9,2,"[%s@%d] Module[%d] parent node : %s",
                          "CTopoDataMgr::DeleteProcedure");
          }
          iVar5 = *(int *)((longlong)plVar16 + 0x1c);
          FUN_180118780(param_1,iVar5);
          puVar7 = *(undefined8 **)(param_1 + 0x40);
          cVar4 = *(char *)((longlong)puVar7[1] + 0x19);
          puVar17 = puVar7;
          puVar12 = (undefined8 *)puVar7[1];
          while (cVar4 == '\0') {
            if (*(int *)(puVar12 + 4) < iVar5) {
              puVar11 = (undefined8 *)puVar12[2];
              puVar12 = puVar17;
            }
            else {
              puVar11 = (undefined8 *)*puVar12;
            }
            puVar17 = puVar12;
            puVar12 = puVar11;
            cVar4 = *(char *)((longlong)puVar11 + 0x19);
          }
          if ((puVar17 == puVar7) || (iVar5 < *(int *)(puVar17 + 4))) {
            local_a0 = puVar7;
            ppuVar10 = &local_a0;
          }
          else {
            local_90 = puVar17;
            ppuVar10 = &local_90;
          }
          local_80 = *ppuVar10;
          if (local_80 != *(undefined8 **)(param_1 + 0x40)) {
            lVar2 = local_80[5];
            while (*(int *)(lVar2 + 0x140) != 0) {
              uVar6 = Concurrency::details::_CurrentScheduler::_Id();
              if (uVar6 == 0xffffffff) {
                _Thrd_yield();
              }
              else {
                Concurrency::details::_Context::_Yield();
              }
            }
            FUN_18006fb40(param_1 + 0x40,local_70,local_80);
          }
          plVar15 = *(longlong **)(param_1 + 0x100);
          if (plVar15 != *(longlong **)(param_1 + 0x108)) {
            do {
              plVar3 = (longlong *)*plVar15;
              if (plVar3 != (longlong *)0x0) {
                (**(code **)(*plVar3 + 0x18))(plVar3,iVar5);
              }
              plVar15 = plVar15 + 1;
            } while (plVar15 != *(longlong **)(param_1 + 0x108));
          }
          local_a8 = iVar5;
          FUN_1801e5810(&DAT_1802b2178);
          FUN_18003c420();
          FUN_1801e5770(&DAT_1802b2178);
          if (0xf < local_50) {
            operator_delete((void *)CONCAT71(uStack_67,local_68));
          }
          if (*(char *)((longlong)plVar16 + 0x19) == '\0') {
            plVar15 = (longlong *)plVar16[2];
            if (*(char *)((longlong)plVar15 + 0x19) == '\0') {
              cVar4 = *(char *)(*plVar15 + 0x19);
              plVar16 = plVar15;
              plVar15 = (longlong *)*plVar15;
              while (cVar4 == '\0') {
                cVar4 = *(char *)(*plVar15 + 0x19);
                plVar16 = plVar15;
                plVar15 = (longlong *)*plVar15;
              }
            }
            else {
              cVar4 = *(char *)(plVar16[1] + 0x19);
              plVar3 = (longlong *)plVar16[1];
              plVar15 = plVar16;
              while ((plVar16 = plVar3, cVar4 == '\0' && (plVar15 == (longlong *)plVar16[2]))) {
                cVar4 = *(char *)(plVar16[1] + 0x19);
                plVar3 = (longlong *)plVar16[1];
                plVar15 = plVar16;
              }
            }
          }
          uVar18 = local_b8;
        } while (plVar16 != (longlong *)*plVar8);
      }
      FUN_1800e47f0(param_1 + 0x10,local_c8);
      plVar8 = (longlong *)FUN_18009e380(param_1 + 0x20,local_c8);
      plVar16 = *(longlong **)*plVar8;
      if (plVar16 != (longlong *)*plVar8) {
        do {
          uVar1 = *(undefined4 *)((longlong)plVar16 + 0x1c);
          local_b0[0] = uVar1;
          FUN_180085560(param_1 + 0xa0,local_b0);
          FUN_180085560(param_1 + 0xb0,local_b0);
          plVar15 = *(longlong **)(param_1 + 0x100);
          if (plVar15 != *(longlong **)(param_1 + 0x108)) {
            do {
              plVar3 = (longlong *)*plVar15;
              if (plVar3 != (longlong *)0x0) {
                (**(code **)(*plVar3 + 0x18))(plVar3,uVar1);
              }
              plVar15 = plVar15 + 1;
            } while (plVar15 != *(longlong **)(param_1 + 0x108));
          }
          if (*(char *)((longlong)plVar16 + 0x19) == '\0') {
            plVar15 = (longlong *)plVar16[2];
            if (*(char *)((longlong)plVar15 + 0x19) == '\0') {
              cVar4 = *(char *)(*plVar15 + 0x19);
              plVar16 = plVar15;
              plVar15 = (longlong *)*plVar15;
              while (cVar4 == '\0') {
                cVar4 = *(char *)(*plVar15 + 0x19);
                plVar16 = plVar15;
                plVar15 = (longlong *)*plVar15;
              }
            }
            else {
              cVar4 = *(char *)(plVar16[1] + 0x19);
              plVar3 = (longlong *)plVar16[1];
              plVar15 = plVar16;
              while ((plVar16 = plVar3, cVar4 == '\0' && (plVar15 == (longlong *)plVar16[2]))) {
                cVar4 = *(char *)(plVar16[1] + 0x19);
                plVar3 = (longlong *)plVar16[1];
                plVar15 = plVar16;
              }
            }
          }
          uVar18 = local_b8;
        } while (plVar16 != (longlong *)*plVar8);
      }
      FUN_1800e47f0(param_1 + 0x20,local_c8);
      puVar7 = *(undefined8 **)(param_1 + 0x30);
      cVar4 = *(char *)((longlong)puVar7[1] + 0x19);
      puVar17 = puVar7;
      puVar12 = (undefined8 *)puVar7[1];
      while (cVar4 == '\0') {
        if (*(int *)(puVar12 + 4) < local_c8[0]) {
          puVar11 = (undefined8 *)puVar12[2];
          puVar12 = puVar17;
        }
        else {
          puVar11 = (undefined8 *)*puVar12;
        }
        puVar17 = puVar12;
        puVar12 = puVar11;
        cVar4 = *(char *)((longlong)puVar11 + 0x19);
      }
      if ((puVar17 == puVar7) || (local_c8[0] < *(int *)(puVar17 + 4))) {
        local_88 = local_c8;
        local_e8 = FUN_18009f6e0(param_1 + 0x30,local_c8[0],&local_88);
        FUN_18009f760(param_1 + 0x30,&local_98,puVar17,local_e8 + 0x20);
        puVar17 = local_98;
      }
      plVar16 = *(longlong **)puVar17[5];
      if (plVar16 != (longlong *)puVar17[5]) {
        do {
          uVar1 = *(undefined4 *)((longlong)plVar16 + 0x1c);
          local_c0[0] = uVar1;
          FUN_1800e47f0(param_1 + 0xd0,local_c0);
          FUN_180085560(param_1 + 0xc0,local_c0);
          FUN_180118780(param_1,uVar1);
          FUN_18011a040(param_1,uVar1);
          plVar8 = *(longlong **)(param_1 + 0x100);
          if (plVar8 != *(longlong **)(param_1 + 0x108)) {
            do {
              plVar15 = (longlong *)*plVar8;
              if (plVar15 != (longlong *)0x0) {
                (**(code **)(*plVar15 + 0x18))(plVar15,uVar1);
              }
              plVar8 = plVar8 + 1;
            } while (plVar8 != *(longlong **)(param_1 + 0x108));
          }
          plVar8 = *(longlong **)(param_1 + 0x100);
          if (plVar8 != *(longlong **)(param_1 + 0x108)) {
            do {
              plVar15 = (longlong *)*plVar8;
              if (plVar15 != (longlong *)0x0) {
                (**(code **)(*plVar15 + 0x28))(plVar15,uVar1);
              }
              plVar8 = plVar8 + 1;
            } while (plVar8 != *(longlong **)(param_1 + 0x108));
          }
          if (*(char *)((longlong)plVar16 + 0x19) == '\0') {
            plVar8 = (longlong *)plVar16[2];
            if (*(char *)((longlong)plVar8 + 0x19) == '\0') {
              cVar4 = *(char *)(*plVar8 + 0x19);
              plVar16 = plVar8;
              plVar8 = (longlong *)*plVar8;
              while (cVar4 == '\0') {
                cVar4 = *(char *)(*plVar8 + 0x19);
                plVar16 = plVar8;
                plVar8 = (longlong *)*plVar8;
              }
            }
            else {
              cVar4 = *(char *)(plVar16[1] + 0x19);
              plVar15 = (longlong *)plVar16[1];
              plVar8 = plVar16;
              while ((plVar16 = plVar15, cVar4 == '\0' && (plVar8 == (longlong *)plVar16[2]))) {
                cVar4 = *(char *)(plVar16[1] + 0x19);
                plVar15 = (longlong *)plVar16[1];
                plVar8 = plVar16;
              }
            }
          }
          uVar18 = local_b8;
        } while (plVar16 != (longlong *)puVar17[5]);
      }
      FUN_1800e47f0(param_1 + 0x30,local_c8);
      FUN_18011a040(param_1,local_c8[0]);
      FUN_180085560(param_1,local_c8);
      iVar5 = local_c8[0];
      plVar16 = *(longlong **)(param_1 + 0x100);
      if (plVar16 != *(longlong **)(param_1 + 0x108)) {
        do {
          plVar8 = (longlong *)*plVar16;
          if (plVar8 != (longlong *)0x0) {
            (**(code **)(*plVar8 + 8))(plVar8,iVar5);
          }
          plVar16 = plVar16 + 1;
        } while (plVar16 != *(longlong **)(param_1 + 0x108));
      }
      uVar13 = 0;
    }
    else {
      uVar13 = 0xe0000300;
    }
  }
  iVar5 = _Mtx_unlock(uVar18);
  if (iVar5 != 0) {
    std::_Throw_C_error(iVar5);
  }
  return uVar13 & 0xffffffff;
}

