
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4
FUN_180109fa0(longlong param_1,undefined4 param_2,undefined4 param_3,undefined8 *param_4,
             undefined8 *param_5,undefined8 *param_6,char param_7)

{
  int *piVar1;
  longlong *plVar2;
  longlong lVar3;
  char cVar4;
  int iVar5;
  undefined4 uVar6;
  undefined8 uVar7;
  longlong *plVar8;
  undefined4 uVar9;
  undefined1 auStack_258 [32];
  undefined4 *local_238;
  undefined8 *local_230;
  undefined8 *local_228;
  undefined8 *local_220;
  undefined4 local_218;
  undefined4 local_210 [2];
  undefined4 local_208;
  undefined4 local_200;
  longlong local_1f8;
  longlong *local_1f0;
  undefined8 local_1e8;
  longlong local_1e0;
  longlong *local_1d8;
  longlong local_1d0;
  longlong *local_1c8;
  longlong local_1c0;
  undefined4 *local_1b8;
  undefined8 *local_1b0;
  longlong local_1a8;
  undefined4 local_1a0 [4];
  undefined8 local_190;
  undefined8 local_188;
  undefined8 local_180 [2];
  undefined8 local_170;
  undefined8 local_168;
  undefined1 local_160 [16];
  undefined8 local_150;
  undefined8 local_148;
  undefined4 local_140 [6];
  undefined8 local_128;
  undefined8 local_120;
  longlong *local_118;
  undefined1 local_110 [32];
  undefined8 *local_f0;
  undefined8 *local_e8;
  undefined8 *local_e0;
  undefined1 local_d8 [8];
  void *local_d0;
  ulonglong local_b8;
  undefined1 local_b0;
  undefined7 uStack_af;
  undefined8 local_a0;
  ulonglong local_98;
  undefined1 local_90;
  undefined7 uStack_8f;
  undefined8 local_80;
  ulonglong local_78;
  ulonglong local_58;
  
  local_120 = 0xfffffffffffffffe;
  local_58 = DAT_1802a6230 ^ (ulonglong)auStack_258;
  local_e0 = param_5;
  local_1b0 = param_6;
  local_f0 = param_6;
  local_1c0 = param_1 + 0x140;
  local_218 = param_2;
  local_210[0] = param_3;
  local_208 = param_2;
  local_200 = param_3;
  local_e8 = param_4;
  iVar5 = _Mtx_lock();
  if (iVar5 != 0) {
    std::_Throw_C_error(iVar5);
  }
  FUN_180108f30(param_1,&local_1f8,param_2);
  if ((local_1f8 == 0) || (cVar4 = FUN_1800dd590(), plVar8 = local_1f0, cVar4 == '\0')) {
    local_1e8 = (undefined8 *)((ulonglong)local_1e8._4_4_ << 0x20);
    FUN_180108f30(param_1,&local_1e0,param_2);
    plVar8 = local_1d8;
    if (local_1e0 == 0) {
      if (local_1d8 != (longlong *)0x0) {
        LOCK();
        plVar2 = local_1d8 + 1;
        *(int *)plVar2 = (int)*plVar2 + -1;
        UNLOCK();
        if ((int)*plVar2 == 0) {
          (**(code **)*local_1d8)(local_1d8);
          LOCK();
          piVar1 = (int *)((longlong)plVar8 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*local_1d8 + 8))();
          }
        }
      }
      uVar9 = 0xe0000316;
    }
    else {
      if (local_1d8 != (longlong *)0x0) {
        LOCK();
        plVar2 = local_1d8 + 1;
        *(int *)plVar2 = (int)*plVar2 + -1;
        UNLOCK();
        if ((int)*plVar2 == 0) {
          (**(code **)*local_1d8)(local_1d8);
          LOCK();
          piVar1 = (int *)((longlong)plVar8 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*local_1d8 + 8))();
          }
        }
        local_200 = local_210[0];
        local_218 = local_208;
        param_3 = local_210[0];
      }
      FUN_18010aa90(param_1,&local_1d0,param_3);
      plVar8 = local_1c8;
      if (local_1d0 == 0) {
        if (local_1c8 != (longlong *)0x0) {
          LOCK();
          plVar2 = local_1c8 + 1;
          *(int *)plVar2 = (int)*plVar2 + -1;
          UNLOCK();
          if ((int)*plVar2 == 0) {
            (**(code **)*local_1c8)(local_1c8);
            LOCK();
            piVar1 = (int *)((longlong)plVar8 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            if (*piVar1 == 0) {
              (**(code **)(*local_1c8 + 8))();
            }
          }
          local_200 = local_210[0];
          local_218 = local_208;
          param_3 = local_210[0];
        }
        if (param_7 == '\0') {
          local_1b8 = (undefined4 *)local_110;
          local_220 = param_6;
          local_228 = param_5;
          local_238 = local_210;
          local_230 = param_4;
          local_1a8 = param_1;
          uVar7 = FUN_18011bac0(local_d8);
          plVar8 = (longlong *)FUN_18011bb40(local_110,uVar7);
          local_118 = plVar8;
          if ((DAT_1802b3980 & 1) == 0) {
            DAT_1802b3980 = DAT_1802b3980 | 1;
            FUN_18015adb0();
            atexit(FUN_180202e30);
          }
          local_1b8 = local_140;
          local_128 = 0;
          FUN_1800f3f70(local_140,plVar8);
          FUN_1800fbd60(&DAT_1802b3998,local_140);
          plVar2 = (longlong *)plVar8[3];
          if (plVar2 != (longlong *)0x0) {
            (**(code **)(*plVar2 + 0x20))(plVar2,plVar2 != plVar8);
            plVar8[3] = 0;
          }
          plVar2 = (longlong *)plVar8[3];
          if (plVar2 != (longlong *)0x0) {
            (**(code **)(*plVar2 + 0x20))(plVar2,plVar2 != plVar8);
            plVar8[3] = 0;
          }
          if (0xf < local_78) {
            operator_delete((void *)CONCAT71(uStack_8f,local_90));
          }
          local_78 = 0xf;
          local_80 = 0;
          local_90 = 0;
          if (0xf < local_98) {
            operator_delete((void *)CONCAT71(uStack_af,local_b0));
          }
          local_98 = 0xf;
          local_a0 = 0;
          local_b0 = 0;
          uVar9 = local_218;
          if (0xf < local_b8) {
            operator_delete(local_d0);
            uVar9 = local_218;
          }
        }
        else {
          local_1e8 = local_180;
          local_1b8 = local_1a0;
          local_168 = 0xf;
          local_170 = 0;
          local_180[0]._0_1_ = 0;
          FUN_180006470(local_180,param_6,0,0xffffffffffffffff);
          local_188 = 0xf;
          local_190 = 0;
          local_1a0[0]._0_1_ = 0;
          FUN_180006470(local_1a0,param_5,0,0xffffffffffffffff);
          local_148 = 0xf;
          local_150 = 0;
          local_160[0] = 0;
          FUN_180006470(local_160,param_4,0,0xffffffffffffffff);
          uVar9 = local_218;
          local_228 = local_180;
          local_230 = (undefined8 *)CONCAT44(local_230._4_4_,1);
          local_238 = local_1a0;
          uVar6 = FUN_180113340(param_1,local_218,param_3,local_160);
          local_1e8 = (undefined8 *)CONCAT44(local_1e8._4_4_,uVar6);
        }
        FUN_1801131b0(param_1,uVar9);
        uVar9 = local_200;
        plVar8 = *(longlong **)(param_1 + 0x100);
        if (plVar8 != *(longlong **)(param_1 + 0x108)) {
          do {
            plVar2 = (longlong *)*plVar8;
            if (plVar2 != (longlong *)0x0) {
              (**(code **)(*plVar2 + 0x10))(plVar2,uVar9);
            }
            plVar8 = plVar8 + 1;
            param_6 = local_1b0;
          } while (plVar8 != *(longlong **)(param_1 + 0x108));
        }
        uVar9 = (undefined4)local_1e8;
      }
      else {
        if (local_1c8 != (longlong *)0x0) {
          LOCK();
          plVar2 = local_1c8 + 1;
          *(int *)plVar2 = (int)*plVar2 + -1;
          UNLOCK();
          if ((int)*plVar2 == 0) {
            (**(code **)*local_1c8)(local_1c8);
            LOCK();
            piVar1 = (int *)((longlong)plVar8 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            if (*piVar1 == 0) {
              (**(code **)(*local_1c8 + 8))();
            }
          }
        }
        uVar9 = 0xe0000303;
      }
    }
    plVar8 = local_1f0;
    if (local_1f0 != (longlong *)0x0) {
      LOCK();
      plVar2 = local_1f0 + 1;
      lVar3 = *plVar2;
      *(int *)plVar2 = (int)*plVar2 + -1;
      UNLOCK();
      if ((int)lVar3 == 1) {
        (**(code **)*local_1f0)(local_1f0);
        LOCK();
        piVar1 = (int *)((longlong)plVar8 + 0xc);
        iVar5 = *piVar1;
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (iVar5 == 1) {
          (**(code **)(*local_1f0 + 8))();
        }
      }
    }
    iVar5 = _Mtx_unlock(local_1c0);
    if (iVar5 != 0) {
      std::_Throw_C_error(iVar5);
    }
    if (0xf < (ulonglong)param_4[3]) {
      operator_delete((void *)*param_4);
    }
    param_4[3] = 0xf;
    param_4[2] = 0;
    *(undefined1 *)param_4 = 0;
    if (0xf < (ulonglong)param_5[3]) {
      operator_delete((void *)*param_5);
    }
    param_5[3] = 0xf;
    param_5[2] = 0;
    *(undefined1 *)param_5 = 0;
    if (0xf < (ulonglong)param_6[3]) {
      operator_delete((void *)*param_6);
    }
  }
  else {
    if (local_1f0 != (longlong *)0x0) {
      LOCK();
      plVar2 = local_1f0 + 1;
      *(int *)plVar2 = (int)*plVar2 + -1;
      UNLOCK();
      if ((int)*plVar2 == 0) {
        (**(code **)*local_1f0)(local_1f0);
        LOCK();
        piVar1 = (int *)((longlong)plVar8 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          (**(code **)(*local_1f0 + 8))();
        }
      }
    }
    iVar5 = _Mtx_unlock(local_1c0);
    if (iVar5 != 0) {
      std::_Throw_C_error(iVar5);
    }
    if (0xf < (ulonglong)param_4[3]) {
      operator_delete((void *)*param_4);
    }
    param_4[3] = 0xf;
    param_4[2] = 0;
    *(undefined1 *)param_4 = 0;
    if (0xf < (ulonglong)param_5[3]) {
      operator_delete((void *)*param_5);
    }
    param_5[3] = 0xf;
    param_5[2] = 0;
    *(undefined1 *)param_5 = 0;
    if (0xf < (ulonglong)param_6[3]) {
      operator_delete((void *)*param_6);
    }
    uVar9 = 0xe0000300;
  }
  param_6[3] = 0xf;
  param_6[2] = 0;
  *(undefined1 *)param_6 = 0;
  return uVar9;
}

