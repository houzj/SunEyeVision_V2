
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_1800cc5c0(longlong param_1,int param_2,int param_3,int param_4,longlong param_5)

{
  longlong *plVar1;
  int *piVar2;
  uint *puVar3;
  ushort uVar4;
  int iVar5;
  void **ppvVar6;
  longlong *plVar7;
  char cVar8;
  int iVar9;
  void **ppvVar10;
  undefined8 *puVar11;
  longlong lVar12;
  undefined8 uVar13;
  undefined8 uVar14;
  undefined4 uVar15;
  undefined4 uVar16;
  undefined4 uVar17;
  undefined1 auStack_2d8 [32];
  undefined4 local_2b8;
  int local_2b0;
  undefined4 local_2a8;
  undefined4 local_2a0;
  int local_298 [2];
  int local_290;
  longlong local_288;
  longlong *local_280;
  undefined8 *local_278;
  longlong local_270;
  longlong *local_268;
  int local_260;
  longlong local_258;
  longlong *local_250;
  longlong local_248;
  longlong *local_240;
  undefined4 *local_238;
  longlong *local_230;
  longlong local_228;
  undefined **local_220;
  code *local_218;
  undefined1 local_210;
  undefined **local_208;
  code *local_200;
  undefined1 local_1f8;
  undefined **local_1f0;
  code *local_1e8;
  undefined1 local_1e0;
  undefined **local_1d8;
  code *local_1d0;
  undefined1 local_1c8;
  undefined **local_1c0;
  code *local_1b8;
  undefined1 local_1b0;
  undefined8 *local_1a8 [2];
  void *local_198;
  undefined8 uStack_190;
  undefined8 local_188;
  undefined8 local_168;
  undefined8 local_160;
  void *local_158 [2];
  void *local_148;
  void *local_140;
  void *local_138 [2];
  void *local_128;
  void *local_120;
  void *local_118 [3];
  ulonglong local_100;
  void *local_f8 [3];
  ulonglong local_e0;
  void *local_d8 [3];
  ulonglong local_c0;
  void *local_b8 [3];
  ulonglong local_a0;
  void *local_98 [3];
  ulonglong local_80;
  ulonglong local_78;
  
  local_160 = 0xfffffffffffffffe;
  local_78 = DAT_1802a6230 ^ (ulonglong)auStack_2d8;
  uVar14 = 0;
  *(uint *)(param_5 + 0x10) = *(uint *)(param_5 + 0x10) | 1;
  *(undefined4 *)(param_5 + 0x18) = 1;
  local_120 = (void *)0xf;
  local_128 = (void *)0x0;
  local_138[0] = (void *)((ulonglong)local_138[0] & 0xffffffffffffff00);
  local_298[0] = param_2;
  local_290 = param_3;
  local_260 = param_4;
  local_228 = param_1;
  FUN_180006300(local_138,&DAT_18021cf35,0);
  local_140 = (void *)0xf;
  local_148 = (void *)0x0;
  local_158[0] = (void *)((ulonglong)local_158[0] & 0xffffffffffffff00);
  FUN_180006300(local_158,&DAT_18021cf35,0);
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  FUN_18010ab20(&DAT_1802b2890,&local_288,param_3);
  if (local_288 == 0) {
    if (local_298[0] == param_3) {
      if ((DAT_1802b2888 & 1) == 0) {
        DAT_1802b2888 = DAT_1802b2888 | 1;
        FUN_180108350();
        atexit(thunk_FUN_180108610);
      }
      FUN_180108f30(&DAT_1802b2890,&local_258,local_298[0]);
      if (local_258 == 0) {
        cVar8 = FUN_18001dbc0(4);
        if (cVar8 != '\0') {
          uVar13 = FUN_18001db50();
          local_2b0 = local_298[0];
          local_2b8 = 0x3e1;
          FUN_180015b40(uVar13,4,"[%s@%d] Invalid procedure id %d","CModuleRstCache::ToProtobuf");
        }
      }
      else {
        ppvVar10 = (void **)FUN_1800dcef0(local_258,local_118);
        if (local_138 != ppvVar10) {
          if ((void *)0xf < local_120) {
            operator_delete(local_138[0]);
          }
          local_120 = (void *)0xf;
          local_128 = (void *)0x0;
          local_138[0] = (void *)((ulonglong)local_138[0] & 0xffffffffffffff00);
          FUN_18001f540(local_138,ppvVar10);
        }
        if (0xf < local_100) {
          operator_delete(local_118[0]);
        }
        ppvVar10 = (void **)FUN_1800dcef0(local_258,local_f8);
        if (local_158 != ppvVar10) {
          if ((void *)0xf < local_140) {
            operator_delete(local_158[0]);
          }
          local_140 = (void *)0xf;
          local_148 = (void *)0x0;
          local_158[0] = (void *)((ulonglong)local_158[0] & 0xffffffffffffff00);
          FUN_18001f540(local_158,ppvVar10);
        }
        if (0xf < local_e0) {
          operator_delete(local_f8[0]);
        }
      }
      plVar7 = local_250;
      if (local_250 != (longlong *)0x0) {
        LOCK();
        plVar1 = local_250 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*local_250)(local_250);
          LOCK();
          piVar2 = (int *)((longlong)plVar7 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*local_250 + 8))();
          }
        }
      }
    }
    else {
      if (5000 < param_3 - 75000U) {
        uVar14 = 0xe0000315;
        *(uint *)(param_5 + 0x10) = *(uint *)(param_5 + 0x10) | 1;
        *(undefined4 *)(param_5 + 0x18) = 2;
        goto LAB_1800cd299;
      }
      FUN_180006300(local_138,"CustomOutputModule",0x12);
      FUN_180006300(local_158,"CustomOutputModule",0x12);
    }
  }
  else {
    ppvVar10 = (void **)FUN_18001ec50(local_288,local_b8);
    if (local_138 != ppvVar10) {
      if ((void *)0xf < local_120) {
        operator_delete(local_138[0]);
      }
      local_120 = (void *)0xf;
      local_128 = (void *)0x0;
      local_138[0] = (void *)((ulonglong)local_138[0] & 0xffffffffffffff00);
      if (ppvVar10[3] < (void *)0x10) {
        if ((longlong)ppvVar10[2] + 1U != 0) {
          memmove(local_138,ppvVar10,(longlong)ppvVar10[2] + 1U);
        }
      }
      else {
        local_138[0] = *ppvVar10;
        *ppvVar10 = (void *)0x0;
      }
      local_128 = ppvVar10[2];
      local_120 = ppvVar10[3];
      ppvVar10[3] = (void *)0xf;
      ppvVar10[2] = (void *)0x0;
      *(undefined1 *)ppvVar10 = 0;
    }
    if (0xf < local_a0) {
      operator_delete(local_b8[0]);
    }
    ppvVar10 = (void **)FUN_18001ec90(local_288,local_98);
    if (local_158 != ppvVar10) {
      if ((void *)0xf < local_140) {
        operator_delete(local_158[0]);
      }
      local_140 = (void *)0xf;
      local_148 = (void *)0x0;
      local_158[0] = (void *)((ulonglong)local_158[0] & 0xffffffffffffff00);
      if (ppvVar10[3] < (void *)0x10) {
        if ((longlong)ppvVar10[2] + 1U != 0) {
          memmove(local_158,ppvVar10,(longlong)ppvVar10[2] + 1U);
        }
      }
      else {
        local_158[0] = *ppvVar10;
        *ppvVar10 = (void *)0x0;
      }
      local_148 = ppvVar10[2];
      local_140 = ppvVar10[3];
      ppvVar10[3] = (void *)0xf;
      ppvVar10[2] = (void *)0x0;
      *(undefined1 *)ppvVar10 = 0;
    }
    if (0xf < local_80) {
      operator_delete(local_98[0]);
    }
  }
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  FUN_180108f30(&DAT_1802b2890,&local_270,local_298[0]);
  plVar7 = local_268;
  if (local_270 == 0) {
    *(uint *)(param_5 + 0x10) = *(uint *)(param_5 + 0x10) | 1;
    *(undefined4 *)(param_5 + 0x18) = 2;
    if (local_268 != (longlong *)0x0) {
      LOCK();
      plVar1 = local_268 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*local_268)(local_268);
        LOCK();
        piVar2 = (int *)((longlong)plVar7 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*local_268 + 8))();
        }
      }
    }
    plVar7 = local_280;
    if (local_280 != (longlong *)0x0) {
      LOCK();
      plVar1 = local_280 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*local_280)(local_280);
        LOCK();
        piVar2 = (int *)((longlong)plVar7 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*local_280 + 8))();
        }
      }
    }
    if ((void *)0xf < local_140) {
      operator_delete(local_158[0]);
    }
    local_140 = (void *)0xf;
    local_148 = (void *)0x0;
    local_158[0] = (void *)((ulonglong)local_158[0] & 0xffffffffffffff00);
    if ((void *)0xf < local_120) {
      operator_delete(local_138[0]);
    }
    return 0xe0000316;
  }
  *(uint *)(param_5 + 0x10) = *(uint *)(param_5 + 0x10) | 0x10;
  if (*(longlong *)(param_5 + 0x30) == 0) {
    puVar11 = operator_new(0x30);
    local_278 = puVar11;
    if (puVar11 == (undefined8 *)0x0) {
      puVar11 = (undefined8 *)0x0;
    }
    else {
      *puVar11 = vm::ModuleInfo::vftable;
      puVar11[1] = 0;
      if (DAT_1802b15f0 != 2) {
        local_220 = google::protobuf::internal::FunctionClosure0::vftable;
        local_218 = FUN_18019ddf0;
        local_210 = 0;
        FUN_18016e380(&DAT_1802b15f0,&local_220);
        FUN_180193c30(&local_220);
      }
      puVar11[2] = 0;
      *(undefined4 *)(puVar11 + 5) = 0;
      ppvVar10 = DAT_1802b15e8;
      puVar11[3] = DAT_1802b15e8;
      puVar11[4] = ppvVar10;
    }
    *(undefined8 **)(param_5 + 0x30) = puVar11;
  }
  lVar12 = *(longlong *)(param_5 + 0x30);
  puVar3 = (uint *)(lVar12 + 0x10);
  *puVar3 = *puVar3 | 1;
  *(int *)(lVar12 + 0x28) = param_3;
  *(uint *)(param_5 + 0x10) = *(uint *)(param_5 + 0x10) | 0x10;
  if (*(longlong *)(param_5 + 0x30) == 0) {
    puVar11 = operator_new(0x30);
    local_278 = puVar11;
    if (puVar11 == (undefined8 *)0x0) {
      puVar11 = (undefined8 *)0x0;
    }
    else {
      *puVar11 = vm::ModuleInfo::vftable;
      puVar11[1] = 0;
      if (DAT_1802b15f0 != 2) {
        local_1f0 = google::protobuf::internal::FunctionClosure0::vftable;
        local_1e8 = FUN_18019ddf0;
        local_1e0 = 0;
        FUN_18016e380(&DAT_1802b15f0,&local_1f0);
        FUN_180193c30(&local_1f0);
      }
      puVar11[2] = 0;
      *(undefined4 *)(puVar11 + 5) = 0;
      ppvVar10 = DAT_1802b15e8;
      puVar11[3] = DAT_1802b15e8;
      puVar11[4] = ppvVar10;
    }
    *(undefined8 **)(param_5 + 0x30) = puVar11;
  }
  lVar12 = *(longlong *)(param_5 + 0x30);
  *(uint *)(lVar12 + 0x10) = *(uint *)(lVar12 + 0x10) | 2;
  ppvVar10 = *(void ***)(lVar12 + 0x18);
  if (ppvVar10 == DAT_1802b15e8) {
    FUN_180001ac0(lVar12 + 0x18,local_138);
  }
  else if (ppvVar10 != local_138) {
    FUN_180006470(ppvVar10,local_138,0,0xffffffffffffffff);
  }
  *(uint *)(param_5 + 0x10) = *(uint *)(param_5 + 0x10) | 0x10;
  if (*(longlong *)(param_5 + 0x30) == 0) {
    puVar11 = operator_new(0x30);
    local_278 = puVar11;
    if (puVar11 == (undefined8 *)0x0) {
      puVar11 = (undefined8 *)0x0;
    }
    else {
      *puVar11 = vm::ModuleInfo::vftable;
      puVar11[1] = 0;
      if (DAT_1802b15f0 != 2) {
        local_208 = google::protobuf::internal::FunctionClosure0::vftable;
        local_200 = FUN_18019ddf0;
        local_1f8 = 0;
        FUN_18016e380(&DAT_1802b15f0,&local_208);
        FUN_180193c30(&local_208);
      }
      puVar11[2] = 0;
      *(undefined4 *)(puVar11 + 5) = 0;
      ppvVar10 = DAT_1802b15e8;
      puVar11[3] = DAT_1802b15e8;
      puVar11[4] = ppvVar10;
    }
    *(undefined8 **)(param_5 + 0x30) = puVar11;
  }
  lVar12 = *(longlong *)(param_5 + 0x30);
  *(uint *)(lVar12 + 0x10) = *(uint *)(lVar12 + 0x10) | 4;
  ppvVar10 = *(void ***)(lVar12 + 0x20);
  if (ppvVar10 == DAT_1802b15e8) {
    FUN_180001ac0(lVar12 + 0x20,local_158);
  }
  else if (ppvVar10 != local_158) {
    FUN_180006470(ppvVar10,local_158,0,0xffffffffffffffff);
  }
  uVar15 = *(undefined4 *)(local_270 + 0x50);
  *(uint *)(param_5 + 0x10) = *(uint *)(param_5 + 0x10) | 8;
  if (*(longlong *)(param_5 + 0x28) == 0) {
    puVar11 = operator_new(0x28);
    local_278 = puVar11;
    if (puVar11 == (undefined8 *)0x0) {
      puVar11 = (undefined8 *)0x0;
    }
    else {
      *puVar11 = vm::ProcedureInfo::vftable;
      puVar11[1] = 0;
      if (DAT_1802b15f0 != 2) {
        local_1c0 = google::protobuf::internal::FunctionClosure0::vftable;
        local_1b8 = FUN_18019ddf0;
        local_1b0 = 0;
        FUN_18016e380(&DAT_1802b15f0,&local_1c0);
        FUN_180193c30(&local_1c0);
      }
      puVar11[2] = 0;
      puVar11[4] = 0;
      puVar11[3] = DAT_1802b15e8;
    }
    *(undefined8 **)(param_5 + 0x28) = puVar11;
  }
  lVar12 = *(longlong *)(param_5 + 0x28);
  puVar3 = (uint *)(lVar12 + 0x10);
  *puVar3 = *puVar3 | 1;
  *(undefined4 *)(lVar12 + 0x20) = uVar15;
  ppvVar10 = (void **)FUN_1800dcef0(local_270,local_d8);
  *(uint *)(param_5 + 0x10) = *(uint *)(param_5 + 0x10) | 8;
  if (*(longlong *)(param_5 + 0x28) == 0) {
    puVar11 = operator_new(0x28);
    local_278 = puVar11;
    if (puVar11 == (undefined8 *)0x0) {
      puVar11 = (undefined8 *)0x0;
    }
    else {
      *puVar11 = vm::ProcedureInfo::vftable;
      puVar11[1] = 0;
      if (DAT_1802b15f0 != 2) {
        local_1d8 = google::protobuf::internal::FunctionClosure0::vftable;
        local_1d0 = FUN_18019ddf0;
        local_1c8 = 0;
        FUN_18016e380(&DAT_1802b15f0,&local_1d8);
        FUN_180193c30(&local_1d8);
      }
      puVar11[2] = 0;
      puVar11[4] = 0;
      puVar11[3] = DAT_1802b15e8;
    }
    *(undefined8 **)(param_5 + 0x28) = puVar11;
  }
  lVar12 = *(longlong *)(param_5 + 0x28);
  *(uint *)(lVar12 + 0x10) = *(uint *)(lVar12 + 0x10) | 2;
  ppvVar6 = *(void ***)(lVar12 + 0x18);
  if (ppvVar6 == DAT_1802b15e8) {
    FUN_180001ac0(lVar12 + 0x18,ppvVar10);
  }
  else if (ppvVar6 != ppvVar10) {
    FUN_180006470(ppvVar6,ppvVar10,0,0xffffffffffffffff);
  }
  if (0xf < local_c0) {
    operator_delete(local_d8[0]);
  }
  lVar12 = FUN_180007410(param_5);
  iVar9 = local_260;
  *(uint *)(lVar12 + 0x10) = *(uint *)(lVar12 + 0x10) | 4;
  *(int *)(lVar12 + 0x24) = local_260;
  uVar15 = 0;
  uVar16 = 0;
  uVar17 = 0;
  FUN_1800cb200(param_1,&local_238,param_3);
  if (local_238 != (undefined4 *)0x0) {
    uVar15 = *local_238;
    uVar16 = local_238[3];
    uVar17 = local_238[4];
  }
  lVar12 = FUN_180007580(param_5);
  *(uint *)(lVar12 + 0x10) = *(uint *)(lVar12 + 0x10) | 1;
  *(undefined4 *)(lVar12 + 0x18) = uVar17;
  lVar12 = FUN_180007580(param_5);
  *(uint *)(lVar12 + 0x10) = *(uint *)(lVar12 + 0x10) | 2;
  *(undefined4 *)(lVar12 + 0x1c) = uVar16;
  lVar12 = FUN_180007580(param_5);
  *(uint *)(lVar12 + 0x10) = *(uint *)(lVar12 + 0x10) | 4;
  *(undefined4 *)(lVar12 + 0x20) = uVar15;
  cVar8 = FUN_1800cb290(param_1,param_3);
  if (cVar8 != '\0') {
    FUN_1800cb190(param_1,&local_248,param_3);
    if (local_248 == 0) {
      cVar8 = FUN_18001dbc0(4);
      if (cVar8 != '\0') {
        uVar14 = FUN_18001db50();
        local_2b8 = 0x44c;
        local_2b0 = param_3;
        FUN_180015b40(uVar14,4,"[%s@%d] Get module result failed, module id=%d",
                      "CModuleRstCache::ToProtobuf");
      }
      *(uint *)(param_5 + 0x10) = *(uint *)(param_5 + 0x10) | 1;
      *(undefined4 *)(param_5 + 0x18) = 2;
      uVar14 = 0xe0000315;
    }
    else {
      uVar15 = 2;
      iVar5 = *(int *)(local_248 + 0x70);
      if (iVar5 == 0) {
        uVar15 = 1;
      }
      else if (iVar5 == 2) {
        uVar15 = 3;
      }
      else if (iVar5 == 3) {
        uVar15 = 4;
      }
      else if (iVar5 == 5) {
        uVar15 = 5;
      }
      *(uint *)(param_5 + 0x10) = *(uint *)(param_5 + 0x10) | 1;
      *(undefined4 *)(param_5 + 0x18) = uVar15;
      FUN_1800cfc60(local_1a8);
      FUN_1800f8790(local_248);
      if (iVar9 != 0) {
        puVar11 = (undefined8 *)FUN_1800cf7a0(local_228 + 0x98,local_298);
        uVar13 = *puVar11;
        local_168 = uVar13;
        iVar9 = _Mtx_lock(uVar13);
        if (iVar9 != 0) {
          std::_Throw_C_error(iVar9);
        }
        FUN_1800d10f0(puVar11 + 2,*local_1a8[0],local_1a8[0]);
        iVar9 = _Mtx_unlock(uVar13);
        param_3 = local_290;
        if (iVar9 != 0) {
          std::_Throw_C_error(iVar9);
          param_3 = local_290;
        }
      }
      iVar9 = *(int *)(local_248 + 0x74);
      *(uint *)(param_5 + 0x10) = *(uint *)(param_5 + 0x10) | 2;
      *(uint *)(param_5 + 0x1c) = (iVar9 != 1) + 1;
      cVar8 = FUN_18001dbc0(0);
      if (cVar8 != '\0') {
        uVar16 = *(undefined4 *)(param_5 + 0x1c);
        uVar13 = FUN_18001db50();
        local_2b8 = 0x440;
        local_2b0 = param_3;
        local_2a8 = uVar16;
        local_2a0 = uVar15;
        FUN_180015b40(uVar13,0,"[%s@%d] Set module[%d] result flag: %d, Status[%d]",
                      "CModuleRstCache::ToProtobuf");
      }
      uVar13 = *(undefined8 *)(local_248 + 0x78);
      lVar12 = FUN_1800073a0(param_5);
      *(uint *)(lVar12 + 0x10) = *(uint *)(lVar12 + 0x10) | 1;
      *(undefined8 *)(lVar12 + 0x18) = uVar13;
      uVar4 = *(ushort *)(local_248 + 0x80);
      lVar12 = FUN_1800073a0(param_5);
      *(uint *)(lVar12 + 0x10) = *(uint *)(lVar12 + 0x10) | 2;
      *(uint *)(lVar12 + 0x20) = (uint)uVar4;
      uVar15 = *(undefined4 *)(local_248 + 0x88);
      *(uint *)(param_5 + 0x10) = *(uint *)(param_5 + 0x10) | 0x80;
      *(undefined4 *)(param_5 + 0x58) = uVar15;
      if (local_198 != (void *)0x0) {
        std::_Container_base0::_Orphan_all((_Container_base0 *)&local_198);
        operator_delete(local_198);
        local_198 = (void *)0x0;
        uStack_190 = 0;
        local_188 = 0;
      }
      FUN_1800d0140(local_1a8);
      operator_delete(local_1a8[0]);
    }
    plVar7 = local_240;
    if (local_240 != (longlong *)0x0) {
      LOCK();
      plVar1 = local_240 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*local_240)(local_240);
        LOCK();
        piVar2 = (int *)((longlong)plVar7 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*local_240 + 8))();
        }
      }
    }
  }
  plVar7 = local_230;
  if (local_230 != (longlong *)0x0) {
    LOCK();
    plVar1 = local_230 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*local_230)(local_230);
      LOCK();
      piVar2 = (int *)((longlong)plVar7 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*local_230 + 8))();
      }
    }
  }
  plVar7 = local_268;
  if (local_268 != (longlong *)0x0) {
    LOCK();
    plVar1 = local_268 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*local_268)(local_268);
      LOCK();
      piVar2 = (int *)((longlong)plVar7 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*local_268 + 8))();
      }
    }
  }
LAB_1800cd299:
  plVar7 = local_280;
  if (local_280 != (longlong *)0x0) {
    LOCK();
    plVar1 = local_280 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*local_280)(local_280);
      LOCK();
      piVar2 = (int *)((longlong)plVar7 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*local_280 + 8))();
      }
    }
  }
  if ((void *)0xf < local_140) {
    operator_delete(local_158[0]);
  }
  local_158[0] = (void *)((ulonglong)local_158[0] & 0xffffffffffffff00);
  local_148 = (void *)0x0;
  local_140 = (void *)0xf;
  if ((void *)0xf < local_120) {
    operator_delete(local_138[0]);
  }
  return uVar14;
}

