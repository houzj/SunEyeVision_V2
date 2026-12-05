
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_180053560(undefined8 param_1,void *param_2,int param_3,longlong param_4)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  int iVar4;
  longlong lVar5;
  void *pvVar6;
  undefined8 uVar7;
  longlong *plVar8;
  undefined1 auStack_138 [48];
  undefined1 local_108;
  int local_100;
  void *local_f8;
  longlong *plStack_f0;
  undefined8 local_e8;
  longlong *plStack_e0;
  undefined8 local_d8;
  longlong *plStack_d0;
  undefined8 local_c8;
  longlong *plStack_c0;
  int local_b8;
  undefined8 local_b0;
  longlong *plStack_a8;
  int local_a0;
  longlong local_98;
  undefined8 local_90;
  undefined1 local_88;
  undefined7 uStack_87;
  undefined8 local_78;
  ulonglong local_70;
  undefined1 local_68;
  undefined7 uStack_67;
  undefined8 local_58;
  ulonglong local_50;
  ulonglong local_48;
  
  local_90 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_138;
  if ((param_2 == (void *)0x0) || (param_3 < 1)) {
    uVar7 = 0xe0000001;
  }
  else {
    uVar7 = 0;
    local_f8 = (void *)0x0;
    plStack_f0 = (longlong *)0x0;
    local_100 = param_3;
    if (DAT_1802b22a0 == 1) {
      local_e8 = 0;
      plStack_e0 = (longlong *)0x0;
      FUN_180071f20(&local_e8,param_2,local_108);
      local_70 = 0xf;
      local_78 = 0;
      local_88 = 0;
      FUN_180006300(&local_88,"GlobalVarData",0xd);
      plVar8 = plStack_e0;
      local_c8 = 0;
      plStack_c0 = (longlong *)0x0;
      if (plStack_e0 != (longlong *)0x0) {
        LOCK();
        *(int *)(plStack_e0 + 1) = (int)plStack_e0[1] + 1;
        UNLOCK();
      }
      FUN_180015c40(&local_c8,local_e8,plStack_e0);
      local_b8 = param_3;
      lVar5 = FUN_18006e0c0(param_4 + 8,&local_88);
      FUN_18001d870(lVar5,&local_c8);
      plVar3 = plStack_c0;
      *(int *)(lVar5 + 0x10) = local_b8;
      if (plStack_c0 != (longlong *)0x0) {
        LOCK();
        plVar1 = plStack_c0 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        plVar8 = plStack_e0;
        if ((int)*plVar1 == 0) {
          (**(code **)*plStack_c0)(plStack_c0);
          LOCK();
          piVar2 = (int *)((longlong)plVar3 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          plVar8 = plStack_e0;
          if (*piVar2 == 0) {
            (**(code **)(*plStack_c0 + 8))();
            plVar8 = plStack_e0;
          }
        }
      }
      if (0xf < local_70) {
        operator_delete((void *)CONCAT71(uStack_87,local_88));
      }
      plVar3 = plStack_e0;
      if (plVar8 != (longlong *)0x0) {
        LOCK();
        plVar8 = plVar8 + 1;
        lVar5 = *plVar8;
        *(int *)plVar8 = (int)*plVar8 + -1;
        UNLOCK();
        if ((int)lVar5 == 1) {
          (**(code **)*plStack_e0)(plStack_e0);
          LOCK();
          piVar2 = (int *)((longlong)plVar3 + 0xc);
          iVar4 = *piVar2;
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (iVar4 == 1) {
            (**(code **)(*plStack_e0 + 8))();
          }
        }
      }
    }
    else {
      pvVar6 = operator_new((longlong)param_3);
      local_d8 = 0;
      plStack_d0 = (longlong *)0x0;
      FUN_180071f20(&local_d8,pvVar6,local_108);
      FUN_18001d870(&local_f8,&local_d8);
      plVar8 = plStack_d0;
      if (plStack_d0 != (longlong *)0x0) {
        LOCK();
        plVar3 = plStack_d0 + 1;
        *(int *)plVar3 = (int)*plVar3 + -1;
        UNLOCK();
        if ((int)*plVar3 == 0) {
          (**(code **)*plStack_d0)(plStack_d0);
          LOCK();
          piVar2 = (int *)((longlong)plVar8 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plStack_d0 + 8))();
          }
        }
      }
      pvVar6 = local_f8;
      memcpy(local_f8,param_2,(longlong)param_3);
      local_98 = param_4 + 0x18;
      iVar4 = _Mtx_lock();
      if (iVar4 != 0) {
        std::_Throw_C_error(iVar4);
      }
      local_50 = 0xf;
      local_58 = 0;
      local_68 = 0;
      FUN_180006300(&local_68,"GlobalVarData",0xd);
      local_b0 = 0;
      plStack_a8 = (longlong *)0x0;
      if (plStack_f0 != (longlong *)0x0) {
        LOCK();
        *(int *)(plStack_f0 + 1) = (int)plStack_f0[1] + 1;
        UNLOCK();
        pvVar6 = local_f8;
      }
      FUN_180015c40(&local_b0,pvVar6,plStack_f0);
      local_a0 = param_3;
      lVar5 = FUN_18006e0c0(param_4 + 8,&local_68);
      FUN_18001d870(lVar5,&local_b0);
      plVar8 = plStack_a8;
      *(int *)(lVar5 + 0x10) = local_a0;
      if (plStack_a8 != (longlong *)0x0) {
        LOCK();
        plVar3 = plStack_a8 + 1;
        lVar5 = *plVar3;
        *(int *)plVar3 = (int)*plVar3 + -1;
        UNLOCK();
        if ((int)lVar5 == 1) {
          (**(code **)*plStack_a8)(plStack_a8);
          LOCK();
          piVar2 = (int *)((longlong)plVar8 + 0xc);
          iVar4 = *piVar2;
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (iVar4 == 1) {
            (**(code **)(*plStack_a8 + 8))();
          }
        }
      }
      if (0xf < local_50) {
        operator_delete((void *)CONCAT71(uStack_67,local_68));
      }
      iVar4 = _Mtx_unlock(local_98);
      if (iVar4 != 0) {
        std::_Throw_C_error(iVar4);
      }
    }
    plVar8 = plStack_f0;
    if (plStack_f0 != (longlong *)0x0) {
      LOCK();
      plVar3 = plStack_f0 + 1;
      lVar5 = *plVar3;
      *(int *)plVar3 = (int)*plVar3 + -1;
      UNLOCK();
      if ((int)lVar5 == 1) {
        (**(code **)*plStack_f0)(plStack_f0);
        LOCK();
        piVar2 = (int *)((longlong)plVar8 + 0xc);
        iVar4 = *piVar2;
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (iVar4 == 1) {
          (**(code **)(*plStack_f0 + 8))();
        }
      }
    }
  }
  return uVar7;
}

