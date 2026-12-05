
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 *
FUN_1800cbec0(undefined8 param_1,undefined4 param_2,undefined4 param_3,longlong param_4,
             longlong param_5,undefined4 param_6,longlong param_7)

{
  longlong *plVar1;
  int *piVar2;
  uint *puVar3;
  undefined4 uVar4;
  longlong lVar5;
  longlong lVar6;
  longlong *plVar7;
  undefined8 *puVar8;
  undefined8 *puVar9;
  longlong lVar10;
  undefined8 *puVar11;
  undefined1 auStack_128 [32];
  undefined8 *local_108;
  longlong local_100;
  longlong *local_f8;
  undefined **local_f0;
  code *local_e8;
  undefined1 local_e0;
  undefined **local_d8;
  code *local_d0;
  undefined1 local_c8;
  undefined **local_c0;
  code *local_b8;
  undefined1 local_b0;
  undefined **local_a8;
  code *local_a0;
  undefined1 local_98;
  undefined **local_90;
  code *local_88;
  undefined1 local_80;
  undefined **local_78;
  code *local_70;
  undefined1 local_68;
  undefined8 local_60;
  void *local_58 [3];
  ulonglong local_40;
  ulonglong local_38;
  
  local_60 = 0xfffffffffffffffe;
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_128;
  puVar8 = (undefined8 *)0x0;
  *(uint *)(param_7 + 0x10) = *(uint *)(param_7 + 0x10) | 1;
  *(undefined4 *)(param_7 + 0x18) = 1;
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  FUN_180108f30(&DAT_1802b2890,&local_100,param_2);
  plVar7 = local_f8;
  if (local_100 == 0) {
    if (local_f8 != (longlong *)0x0) {
      LOCK();
      plVar1 = local_f8 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*local_f8)(local_f8);
        LOCK();
        piVar2 = (int *)((longlong)plVar7 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*local_f8 + 8))();
        }
      }
    }
    puVar8 = (undefined8 *)0xe0000316;
  }
  else {
    *(uint *)(param_7 + 0x10) = *(uint *)(param_7 + 0x10) | 0x10;
    if (*(longlong *)(param_7 + 0x30) == 0) {
      puVar9 = operator_new(0x30);
      puVar11 = puVar8;
      local_108 = puVar9;
      if (puVar9 != (undefined8 *)0x0) {
        *puVar9 = vm::ModuleInfo::vftable;
        puVar9[1] = 0;
        if (DAT_1802b15f0 != 2) {
          local_c0 = google::protobuf::internal::FunctionClosure0::vftable;
          local_b8 = FUN_18019ddf0;
          local_b0 = 0;
          FUN_18016e380(&DAT_1802b15f0,&local_c0);
          FUN_180193c30(&local_c0);
        }
        puVar9[2] = 0;
        *(undefined4 *)(puVar9 + 5) = 0;
        lVar10 = DAT_1802b15e8;
        puVar9[3] = DAT_1802b15e8;
        puVar9[4] = lVar10;
        puVar11 = puVar9;
      }
      *(undefined8 **)(param_7 + 0x30) = puVar11;
    }
    lVar10 = *(longlong *)(param_7 + 0x30);
    puVar3 = (uint *)(lVar10 + 0x10);
    *puVar3 = *puVar3 | 1;
    *(undefined4 *)(lVar10 + 0x28) = param_3;
    *(uint *)(param_7 + 0x10) = *(uint *)(param_7 + 0x10) | 0x10;
    if (*(longlong *)(param_7 + 0x30) == 0) {
      puVar9 = operator_new(0x30);
      puVar11 = puVar8;
      local_108 = puVar9;
      if (puVar9 != (undefined8 *)0x0) {
        *puVar9 = vm::ModuleInfo::vftable;
        puVar9[1] = 0;
        if (DAT_1802b15f0 != 2) {
          local_f0 = google::protobuf::internal::FunctionClosure0::vftable;
          local_e8 = FUN_18019ddf0;
          local_e0 = 0;
          FUN_18016e380(&DAT_1802b15f0,&local_f0);
          FUN_180193c30(&local_f0);
        }
        puVar9[2] = 0;
        *(undefined4 *)(puVar9 + 5) = 0;
        lVar10 = DAT_1802b15e8;
        puVar9[3] = DAT_1802b15e8;
        puVar9[4] = lVar10;
        puVar11 = puVar9;
      }
      *(undefined8 **)(param_7 + 0x30) = puVar11;
    }
    lVar10 = *(longlong *)(param_7 + 0x30);
    *(uint *)(lVar10 + 0x10) = *(uint *)(lVar10 + 0x10) | 2;
    lVar5 = *(longlong *)(lVar10 + 0x18);
    if (lVar5 == DAT_1802b15e8) {
      FUN_180001ac0(lVar10 + 0x18,param_4);
    }
    else if (lVar5 != param_4) {
      FUN_180006470(lVar5,param_4,0,0xffffffffffffffff);
    }
    *(uint *)(param_7 + 0x10) = *(uint *)(param_7 + 0x10) | 0x10;
    if (*(longlong *)(param_7 + 0x30) == 0) {
      puVar9 = operator_new(0x30);
      puVar11 = puVar8;
      local_108 = puVar9;
      if (puVar9 != (undefined8 *)0x0) {
        *puVar9 = vm::ModuleInfo::vftable;
        puVar9[1] = 0;
        if (DAT_1802b15f0 != 2) {
          local_90 = google::protobuf::internal::FunctionClosure0::vftable;
          local_88 = FUN_18019ddf0;
          local_80 = 0;
          FUN_18016e380(&DAT_1802b15f0,&local_90);
          FUN_180193c30(&local_90);
        }
        puVar9[2] = 0;
        *(undefined4 *)(puVar9 + 5) = 0;
        lVar10 = DAT_1802b15e8;
        puVar9[3] = DAT_1802b15e8;
        puVar9[4] = lVar10;
        puVar11 = puVar9;
      }
      *(undefined8 **)(param_7 + 0x30) = puVar11;
    }
    lVar10 = *(longlong *)(param_7 + 0x30);
    *(uint *)(lVar10 + 0x10) = *(uint *)(lVar10 + 0x10) | 4;
    lVar5 = *(longlong *)(lVar10 + 0x20);
    if (lVar5 == DAT_1802b15e8) {
      FUN_180001ac0(lVar10 + 0x20,param_5);
    }
    else if (lVar5 != param_5) {
      FUN_180006470(lVar5,param_5,0,0xffffffffffffffff);
    }
    uVar4 = *(undefined4 *)(local_100 + 0x50);
    *(uint *)(param_7 + 0x10) = *(uint *)(param_7 + 0x10) | 8;
    if (*(longlong *)(param_7 + 0x28) == 0) {
      puVar9 = operator_new(0x28);
      puVar11 = puVar8;
      local_108 = puVar9;
      if (puVar9 != (undefined8 *)0x0) {
        *puVar9 = vm::ProcedureInfo::vftable;
        puVar9[1] = 0;
        if (DAT_1802b15f0 != 2) {
          local_d8 = google::protobuf::internal::FunctionClosure0::vftable;
          local_d0 = FUN_18019ddf0;
          local_c8 = 0;
          FUN_18016e380(&DAT_1802b15f0,&local_d8);
          FUN_180193c30(&local_d8);
        }
        puVar9[2] = 0;
        puVar9[4] = 0;
        puVar9[3] = DAT_1802b15e8;
        puVar11 = puVar9;
      }
      *(undefined8 **)(param_7 + 0x28) = puVar11;
    }
    lVar10 = *(longlong *)(param_7 + 0x28);
    puVar3 = (uint *)(lVar10 + 0x10);
    *puVar3 = *puVar3 | 1;
    *(undefined4 *)(lVar10 + 0x20) = uVar4;
    lVar10 = FUN_1800dcef0(local_100,local_58);
    *(uint *)(param_7 + 0x10) = *(uint *)(param_7 + 0x10) | 8;
    if (*(longlong *)(param_7 + 0x28) == 0) {
      puVar9 = operator_new(0x28);
      puVar11 = puVar8;
      local_108 = puVar9;
      if (puVar9 != (undefined8 *)0x0) {
        *puVar9 = vm::ProcedureInfo::vftable;
        puVar9[1] = 0;
        if (DAT_1802b15f0 != 2) {
          local_a8 = google::protobuf::internal::FunctionClosure0::vftable;
          local_a0 = FUN_18019ddf0;
          local_98 = 0;
          FUN_18016e380(&DAT_1802b15f0,&local_a8);
          FUN_180193c30(&local_a8);
        }
        puVar9[2] = 0;
        puVar9[4] = 0;
        puVar9[3] = DAT_1802b15e8;
        puVar11 = puVar9;
      }
      *(undefined8 **)(param_7 + 0x28) = puVar11;
    }
    lVar5 = *(longlong *)(param_7 + 0x28);
    *(uint *)(lVar5 + 0x10) = *(uint *)(lVar5 + 0x10) | 2;
    lVar6 = *(longlong *)(lVar5 + 0x18);
    if (lVar6 == DAT_1802b15e8) {
      FUN_180001ac0(lVar5 + 0x18,lVar10);
    }
    else if (lVar6 != lVar10) {
      FUN_180006470(lVar6,lVar10,0,0xffffffffffffffff);
    }
    if (0xf < local_40) {
      operator_delete(local_58[0]);
    }
    *(uint *)(param_7 + 0x10) = *(uint *)(param_7 + 0x10) | 8;
    if (*(longlong *)(param_7 + 0x28) == 0) {
      puVar9 = operator_new(0x28);
      puVar11 = puVar8;
      local_108 = puVar9;
      if (puVar9 != (undefined8 *)0x0) {
        *puVar9 = vm::ProcedureInfo::vftable;
        puVar9[1] = 0;
        if (DAT_1802b15f0 != 2) {
          local_78 = google::protobuf::internal::FunctionClosure0::vftable;
          local_70 = FUN_18019ddf0;
          local_68 = 0;
          FUN_18016e380(&DAT_1802b15f0,&local_78);
          FUN_180193c30(&local_78);
        }
        puVar9[2] = 0;
        puVar9[4] = 0;
        puVar9[3] = DAT_1802b15e8;
        puVar11 = puVar9;
      }
      *(undefined8 **)(param_7 + 0x28) = puVar11;
    }
    lVar10 = *(longlong *)(param_7 + 0x28);
    puVar3 = (uint *)(lVar10 + 0x10);
    *puVar3 = *puVar3 | 4;
    *(undefined4 *)(lVar10 + 0x24) = param_6;
    *(uint *)(param_7 + 0x10) = *(uint *)(param_7 + 0x10) | 0x40;
    if (*(longlong *)(param_7 + 0x50) == 0) {
      puVar9 = operator_new(0x28);
      puVar11 = puVar8;
      if (puVar9 != (undefined8 *)0x0) {
        *puVar9 = vm::TimeRecord::vftable;
        puVar9[1] = 0;
        *(undefined8 *)((longlong)puVar9 + 0x14) = 0;
        *(undefined8 *)((longlong)puVar9 + 0x1c) = 0;
        *(undefined4 *)(puVar9 + 2) = 0;
        puVar11 = puVar9;
      }
      *(undefined8 **)(param_7 + 0x50) = puVar11;
    }
    lVar10 = *(longlong *)(param_7 + 0x50);
    puVar3 = (uint *)(lVar10 + 0x10);
    *puVar3 = *puVar3 | 1;
    *(undefined4 *)(lVar10 + 0x18) = 0;
    *(uint *)(param_7 + 0x10) = *(uint *)(param_7 + 0x10) | 0x40;
    if (*(longlong *)(param_7 + 0x50) == 0) {
      puVar9 = operator_new(0x28);
      puVar11 = puVar8;
      if (puVar9 != (undefined8 *)0x0) {
        *puVar9 = vm::TimeRecord::vftable;
        puVar9[1] = 0;
        *(undefined8 *)((longlong)puVar9 + 0x14) = 0;
        *(undefined8 *)((longlong)puVar9 + 0x1c) = 0;
        *(undefined4 *)(puVar9 + 2) = 0;
        puVar11 = puVar9;
      }
      *(undefined8 **)(param_7 + 0x50) = puVar11;
    }
    lVar10 = *(longlong *)(param_7 + 0x50);
    puVar3 = (uint *)(lVar10 + 0x10);
    *puVar3 = *puVar3 | 2;
    *(undefined4 *)(lVar10 + 0x1c) = 0;
    *(uint *)(param_7 + 0x10) = *(uint *)(param_7 + 0x10) | 0x40;
    if (*(longlong *)(param_7 + 0x50) == 0) {
      puVar9 = operator_new(0x28);
      puVar11 = puVar8;
      if (puVar9 != (undefined8 *)0x0) {
        *puVar9 = vm::TimeRecord::vftable;
        puVar9[1] = 0;
        *(undefined8 *)((longlong)puVar9 + 0x14) = 0;
        *(undefined8 *)((longlong)puVar9 + 0x1c) = 0;
        *(undefined4 *)(puVar9 + 2) = 0;
        puVar11 = puVar9;
      }
      *(undefined8 **)(param_7 + 0x50) = puVar11;
    }
    plVar7 = local_f8;
    lVar10 = *(longlong *)(param_7 + 0x50);
    puVar3 = (uint *)(lVar10 + 0x10);
    *puVar3 = *puVar3 | 4;
    *(undefined4 *)(lVar10 + 0x20) = 0;
    if (local_f8 != (longlong *)0x0) {
      LOCK();
      plVar1 = local_f8 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*local_f8)(local_f8);
        LOCK();
        piVar2 = (int *)((longlong)plVar7 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*local_f8 + 8))();
        }
      }
    }
  }
  return puVar8;
}

