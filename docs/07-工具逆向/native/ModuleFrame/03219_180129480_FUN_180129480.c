
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_180129480(undefined8 param_1,longlong param_2,int param_3,undefined4 *param_4)

{
  longlong *plVar1;
  int *piVar2;
  undefined4 uVar3;
  longlong *plVar4;
  char cVar5;
  int iVar6;
  int iVar7;
  undefined8 uVar8;
  undefined1 auStack_f8 [32];
  undefined4 local_d8;
  int local_d0;
  int local_c8;
  undefined8 *local_c0;
  longlong local_b8;
  longlong *local_b0;
  longlong local_a8;
  longlong *local_a0;
  longlong local_98;
  longlong *local_90;
  undefined *local_88;
  undefined *local_80;
  undefined8 local_78;
  undefined *local_70;
  void *local_68 [3];
  ulonglong local_50;
  ulonglong local_48;
  
  local_78 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_f8;
  if ((param_2 == 0) || (param_4 == (undefined4 *)0x0)) {
    iVar6 = -0x1fffffff;
  }
  else {
    if ((DAT_1802b2888 & 1) == 0) {
      DAT_1802b2888 = DAT_1802b2888 | 1;
      FUN_180108350();
      atexit(thunk_FUN_180108610);
      if ((DAT_1802b2888 & 1) == 0) {
        DAT_1802b2888 = DAT_1802b2888 | 1;
        FUN_180108350();
        atexit(thunk_FUN_180108610);
      }
    }
    if ((DAT_1802b22c0 & 1) == 0) {
      DAT_1802b22c0 = DAT_1802b22c0 | 1;
      FUN_18003fe10();
      atexit(thunk_FUN_180040190);
    }
    do {
      iVar6 = FUN_18012ffc0(&DAT_1802b2320,&DAT_1802b29c8,&DAT_1802b29d0);
    } while (iVar6 != -1);
    if ((DAT_1802b22c0 & 1) == 0) {
      DAT_1802b22c0 = DAT_1802b22c0 | 1;
      FUN_18003fe10();
      atexit(thunk_FUN_180040190);
    }
    local_70 = &DAT_1802b2320;
    if ((DAT_1802b2888 & 1) == 0) {
      DAT_1802b2888 = DAT_1802b2888 | 1;
      FUN_180108350();
      atexit(thunk_FUN_180108610);
    }
    local_80 = &DAT_1802b29c8;
    if ((DAT_1802b2888 & 1) == 0) {
      DAT_1802b2888 = DAT_1802b2888 | 1;
      FUN_180108350();
      atexit(thunk_FUN_180108610);
    }
    local_88 = &DAT_1802b29d0;
    if ((DAT_1802b22c0 & 1) == 0) {
      DAT_1802b22c0 = DAT_1802b22c0 | 1;
      FUN_18003fe10();
      atexit(thunk_FUN_180040190);
    }
    iVar6 = FUN_180058190(&DAT_1802b22d0);
    if (iVar6 == 0) {
      if ((DAT_1802b3ac8 & 1) == 0) {
        DAT_1802b3ac8 = DAT_1802b3ac8 | 1;
        FUN_1800b5450();
        atexit((_func_5014 *)&LAB_180202e80);
      }
      iVar6 = FUN_1800b6e70();
      if (iVar6 == -1) {
        cVar5 = FUN_18001dbc0(4);
        if (cVar5 != '\0') {
          uVar8 = FUN_18001db50();
          local_d8 = 0xc31;
          FUN_180015b40(uVar8,4,"[%s@%d] Invalid module handle, can not find any module from it",
                        "CUserModuleDelegate::RunModuleById");
        }
        iVar6 = -0x1ffffffa;
      }
      else if (iVar6 == param_3) {
        cVar5 = FUN_18001dbc0(4);
        if (cVar5 != '\0') {
          uVar8 = FUN_18001db50();
          local_d8 = 0xc38;
          FUN_180015b40(uVar8,4,"[%s@%d] Module can not run itself in process operation",
                        "CUserModuleDelegate::RunModuleById");
        }
        iVar6 = -0x1fffffff;
      }
      else {
        if ((DAT_1802b2888 & 1) == 0) {
          DAT_1802b2888 = DAT_1802b2888 | 1;
          FUN_180108350();
          atexit(thunk_FUN_180108610);
        }
        FUN_18010aa90(&DAT_1802b2890,&local_a8,iVar6);
        if ((DAT_1802b2888 & 1) == 0) {
          DAT_1802b2888 = DAT_1802b2888 | 1;
          FUN_180108350();
          atexit(thunk_FUN_180108610);
        }
        FUN_18010aa90(&DAT_1802b2890,&local_b8,param_3);
        if ((local_a8 == 0) || (local_b8 == 0)) {
          cVar5 = FUN_18001dbc0(4);
          if (cVar5 != '\0') {
            uVar8 = FUN_18001db50();
            local_d8 = 0xc41;
            local_d0 = iVar6;
            local_c8 = param_3;
            FUN_180015b40(uVar8,4,"[%s@%d] Module not found, id may not be correct, id=%d, runid=%d"
                          ,"CUserModuleDelegate::RunModuleById");
          }
          iVar6 = -0x1ffffcfe;
        }
        else if ((*(int *)(local_a8 + 0x28) == 10999) ||
                (*(int *)(local_a8 + 0x28) == *(int *)(local_b8 + 0x28))) {
          uVar3 = *(undefined4 *)(local_b8 + 0x28);
          if ((DAT_1802b2888 & 1) == 0) {
            DAT_1802b2888 = DAT_1802b2888 | 1;
            FUN_180108350();
            atexit(thunk_FUN_180108610);
          }
          FUN_180108f30(&DAT_1802b2890,&local_98,uVar3);
          if (local_98 == 0) {
            iVar6 = -0x1ffffcea;
          }
          else {
            cVar5 = FUN_18001dbc0(1);
            if (cVar5 != '\0') {
              local_c0 = (undefined8 *)FUN_18008f870(local_68,*param_4);
              if (0xf < (ulonglong)local_c0[3]) {
                local_c0 = (undefined8 *)*local_c0;
              }
              uVar8 = FUN_18001db50();
              local_d8 = 0xc56;
              local_d0 = iVar6;
              local_c8 = param_3;
              FUN_180015b40(uVar8,1,
                            "[%s@%d] Module[%d] run module[%d] in its process, error code=%s",
                            "CUserModuleDelegate::RunModuleById");
              if (0xf < local_50) {
                operator_delete(local_68[0]);
              }
            }
            iVar6 = FUN_1800de110(local_98,param_3,0,0);
            *param_4 = *(undefined4 *)(local_b8 + 0x7c);
          }
          plVar4 = local_90;
          if (local_90 != (longlong *)0x0) {
            LOCK();
            plVar1 = local_90 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)*plVar1 == 0) {
              (**(code **)*local_90)(local_90);
              LOCK();
              piVar2 = (int *)((longlong)plVar4 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*local_90 + 8))();
              }
            }
          }
        }
        else {
          cVar5 = FUN_18001dbc0(4);
          if (cVar5 != '\0') {
            uVar8 = FUN_18001db50();
            local_d8 = 0xc49;
            FUN_180015b40(uVar8,4,"[%s@%d] Should not call it across procedures",
                          "CUserModuleDelegate::RunModuleById");
          }
          iVar6 = -0x1fffffff;
        }
        plVar4 = local_b0;
        if (local_b0 != (longlong *)0x0) {
          LOCK();
          plVar1 = local_b0 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*local_b0)(local_b0);
            LOCK();
            piVar2 = (int *)((longlong)plVar4 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*local_b0 + 8))();
            }
          }
        }
        plVar4 = local_a0;
        if (local_a0 != (longlong *)0x0) {
          LOCK();
          plVar1 = local_a0 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*local_a0)(local_a0);
            LOCK();
            piVar2 = (int *)((longlong)plVar4 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*local_a0 + 8))();
            }
          }
        }
      }
    }
    iVar7 = _Mtx_unlock(&DAT_1802b29d0);
    if (iVar7 != 0) {
      std::_Throw_C_error(iVar7);
    }
    iVar7 = _Mtx_unlock(&DAT_1802b29c8);
    if (iVar7 != 0) {
      std::_Throw_C_error(iVar7);
    }
    iVar7 = _Mtx_unlock(&DAT_1802b2320);
    if (iVar7 != 0) {
      std::_Throw_C_error(iVar7);
    }
  }
  return iVar6;
}

