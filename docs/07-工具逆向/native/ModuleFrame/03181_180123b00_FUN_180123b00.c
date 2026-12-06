
int FUN_180123b00(undefined8 param_1,int *param_2,undefined8 param_3)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  char cVar4;
  int iVar5;
  int iVar6;
  undefined8 uVar7;
  undefined8 in_stack_ffffffffffffffa0;
  undefined4 uVar8;
  longlong local_40;
  longlong *local_38;
  
  if (param_2 == (int *)0x0) {
    cVar4 = FUN_18001dbc0(4);
    if (cVar4 != '\0') {
      uVar7 = FUN_18001db50();
      FUN_180015b40(uVar7,4,"[%s@%d] Param value is null","CUserModuleDelegate::TryRunProcedureOnce"
                    ,0x6e0);
    }
    iVar5 = -0x1fffffff;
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
      iVar5 = FUN_18012ffc0(&DAT_1802b2320,&DAT_1802b29c8,&DAT_1802b29d0);
      uVar8 = (undefined4)((ulonglong)in_stack_ffffffffffffffa0 >> 0x20);
    } while (iVar5 != -1);
    if ((DAT_1802b22c0 & 1) == 0) {
      DAT_1802b22c0 = DAT_1802b22c0 | 1;
      FUN_18003fe10();
      atexit(thunk_FUN_180040190);
    }
    if ((DAT_1802b2888 & 1) == 0) {
      DAT_1802b2888 = DAT_1802b2888 | 1;
      FUN_180108350();
      atexit(thunk_FUN_180108610);
    }
    if ((DAT_1802b2888 & 1) == 0) {
      DAT_1802b2888 = DAT_1802b2888 | 1;
      FUN_180108350();
      atexit(thunk_FUN_180108610);
    }
    if ((DAT_1802b22c0 & 1) == 0) {
      DAT_1802b22c0 = DAT_1802b22c0 | 1;
      FUN_18003fe10();
      atexit(thunk_FUN_180040190);
    }
    iVar5 = FUN_180058190(&DAT_1802b22d0);
    if (iVar5 == 0) {
      if ((DAT_1802b3ac8 & 1) == 0) {
        DAT_1802b3ac8 = DAT_1802b3ac8 | 1;
        FUN_1800b5450();
        atexit((_func_5014 *)&LAB_180202e80);
      }
      iVar5 = *param_2;
      if (iVar5 == -1) {
        cVar4 = FUN_18001dbc0(4);
        if (cVar4 != '\0') {
          uVar7 = FUN_18001db50();
          FUN_180015b40(uVar7,4,"[%s@%d] Invalid module handle, can not find any module from it",
                        "CUserModuleDelegate::TryRunProcedureOnce",0x6f2);
        }
        iVar5 = -0x1ffffffa;
      }
      else {
        uVar7 = FUN_18008e6f0();
        FUN_18010aa90(uVar7,&local_40,iVar5);
        if (local_40 == 0) {
          cVar4 = FUN_18001dbc0(4);
          if (cVar4 != '\0') {
            uVar7 = FUN_18001db50();
            FUN_180015b40(uVar7,4,"[%s@%d] Can not find any module from the module Id %d",
                          "CUserModuleDelegate::TryRunProcedureOnce",0x6fa,CONCAT44(uVar8,iVar5));
          }
          iVar5 = -0x1ffffcfe;
        }
        else {
          iVar5 = FUN_1801285e0(0,*(undefined4 *)(local_40 + 0x28),param_3,0,0,0,1);
        }
        plVar3 = local_38;
        if (local_38 != (longlong *)0x0) {
          LOCK();
          plVar1 = local_38 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*local_38)(local_38);
            LOCK();
            piVar2 = (int *)((longlong)plVar3 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*local_38 + 8))();
            }
          }
        }
      }
    }
    iVar6 = _Mtx_unlock(&DAT_1802b29d0);
    if (iVar6 != 0) {
      std::_Throw_C_error(iVar6);
    }
    iVar6 = _Mtx_unlock(&DAT_1802b29c8);
    if (iVar6 != 0) {
      std::_Throw_C_error(iVar6);
    }
    iVar6 = _Mtx_unlock(&DAT_1802b2320);
    if (iVar6 != 0) {
      std::_Throw_C_error(iVar6);
    }
  }
  return iVar5;
}

