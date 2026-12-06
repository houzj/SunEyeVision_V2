
int FUN_180124b90(ulonglong param_1,longlong param_2,void *param_3)

{
  longlong *plVar1;
  undefined4 uVar2;
  longlong *plVar3;
  char cVar4;
  int iVar5;
  int iVar6;
  undefined8 uVar7;
  ulonglong *puVar8;
  int *piVar9;
  ulonglong uVar10;
  ulonglong local_res8;
  int local_res10 [4];
  int local_res20 [2];
  undefined8 in_stack_ffffffffffffff58;
  undefined4 uVar12;
  longlong lVar11;
  longlong lVar13;
  undefined4 uVar14;
  int local_88 [2];
  undefined8 local_80;
  longlong local_78;
  longlong *local_70;
  longlong local_68;
  longlong *local_60;
  longlong local_58;
  longlong *local_50;
  longlong local_48;
  longlong *local_40;
  
  uVar12 = (undefined4)((ulonglong)in_stack_ffffffffffffff58 >> 0x20);
  local_80 = 0xfffffffffffffffe;
  local_res8 = param_1;
  if ((param_2 == 0) || (param_3 == (void *)0x0)) {
    cVar4 = FUN_18001dbc0(4);
    if (cVar4 != '\0') {
      uVar7 = FUN_18001db50();
      FUN_180015b40(uVar7,4,"[%s@%d] Param value is null",
                    "CUserModuleDelegate::GetModuleRuntimeInfo",CONCAT44(uVar12,0x7e8));
    }
    iVar6 = -0x1fffffff;
  }
  else {
    memset(param_3,0,0x2b0);
    if ((DAT_1802b3ac8 & 1) == 0) {
      DAT_1802b3ac8 = DAT_1802b3ac8 | 1;
      FUN_1800b5450();
      atexit((_func_5014 *)&LAB_180202e80);
    }
    uVar10 = (ulonglong)DAT_1802b3ac8;
    iVar5 = FUN_1800b6e70(uVar10,param_2);
    if ((uVar10 & 1) == 0) {
      DAT_1802b3ac8 = (uint)uVar10 | 1;
      FUN_1800b5450();
      atexit((_func_5014 *)&LAB_180202e80);
    }
    uVar7 = FUN_1800b78d0();
    if (iVar5 == -1) {
      cVar4 = FUN_18001dbc0(4);
      if (cVar4 != '\0') {
        uVar7 = FUN_18001db50();
        FUN_180015b40(uVar7,4,"[%s@%d] Invalid module handle, can not find any module from it",
                      "CUserModuleDelegate::GetModuleRuntimeInfo",CONCAT44(uVar12,0x7f5));
      }
      iVar6 = -0x1ffffffa;
    }
    else {
      lVar13 = (longlong)param_3 + 0x10;
      lVar11 = (longlong)param_3 + 8;
      uVar7 = FUN_18008e7e0(uVar7);
      iVar6 = FUN_1800ca180(uVar7,iVar5,param_3,(longlong)param_3 + 4,lVar11,lVar13,
                            (longlong)param_3 + 0x18);
      uVar12 = (undefined4)((ulonglong)lVar11 >> 0x20);
      uVar14 = (undefined4)((ulonglong)lVar13 >> 0x20);
      if (iVar6 == 0) {
        if ((DAT_1802b2888 & 1) == 0) {
          DAT_1802b2888 = DAT_1802b2888 | 1;
          FUN_180108350();
          atexit(thunk_FUN_180108610);
        }
        FUN_180110b00(&DAT_1802b2890,&local_48,iVar5);
        if (local_48 == 0) {
          if ((DAT_1802b2888 & 1) == 0) {
            DAT_1802b2888 = DAT_1802b2888 | 1;
            FUN_180108350();
            atexit(thunk_FUN_180108610);
          }
          FUN_180110bb0(&DAT_1802b2890,&local_78,iVar5);
          plVar3 = local_70;
          if (local_78 != 0) {
            *(undefined1 *)((longlong)param_3 + 0x20) = 1;
            local_res20[0] = 0;
            local_88[0] = *(int *)(local_78 + 0x220) - *(int *)(local_78 + 0x21c);
            piVar9 = local_res20;
            if (-1 < local_88[0]) {
              piVar9 = local_88;
            }
            *(int *)((longlong)param_3 + 0x28) = *piVar9;
            *(undefined4 *)((longlong)param_3 + 0x24) = *(undefined4 *)(local_78 + 0x22c);
          }
          if (local_70 != (longlong *)0x0) {
            LOCK();
            plVar1 = local_70 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)*plVar1 == 0) {
              (**(code **)*local_70)(local_70);
              LOCK();
              piVar9 = (int *)((longlong)plVar3 + 0xc);
              *piVar9 = *piVar9 + -1;
              UNLOCK();
              if (*piVar9 == 0) {
                (**(code **)(*local_70 + 8))();
              }
            }
          }
        }
        else {
          *(undefined1 *)((longlong)param_3 + 0x20) = 1;
          local_res8 = local_res8 & 0xffffffff00000000;
          local_res10[0] = *(int *)(local_48 + 0x164) - *(int *)(local_48 + 0x160);
          puVar8 = &local_res8;
          if (-1 < local_res10[0]) {
            puVar8 = (ulonglong *)local_res10;
          }
          *(int *)((longlong)param_3 + 0x28) = (int)*puVar8;
          *(undefined4 *)((longlong)param_3 + 0x24) = *(undefined4 *)(local_48 + 0x16c);
        }
        if ((DAT_1802b2888 & 1) == 0) {
          DAT_1802b2888 = DAT_1802b2888 | 1;
          FUN_180108350();
          atexit(thunk_FUN_180108610);
        }
        FUN_18010aa90(&DAT_1802b2890,&local_58,iVar5);
        if (local_58 != 0) {
          uVar2 = *(undefined4 *)(local_58 + 0x28);
          if ((DAT_1802b2888 & 1) == 0) {
            DAT_1802b2888 = DAT_1802b2888 | 1;
            FUN_180108350();
            atexit(thunk_FUN_180108610);
          }
          FUN_180108f30(&DAT_1802b2890,&local_68,uVar2);
          if (local_68 == 0) {
            cVar4 = FUN_18001dbc0(4);
            if (cVar4 != '\0') {
              uVar2 = *(undefined4 *)(local_58 + 0x28);
              uVar7 = FUN_18001db50();
              FUN_180015b40(uVar7,4,"[%s@%d] Can not find procedure, id=%d",
                            "CUserModuleDelegate::GetModuleRuntimeInfo",CONCAT44(uVar12,0x81b),
                            CONCAT44(uVar14,uVar2));
            }
          }
          else {
            *(undefined4 *)((longlong)param_3 + 0xac) = *(undefined4 *)(local_68 + 0xe0);
          }
          plVar3 = local_60;
          if (local_60 != (longlong *)0x0) {
            LOCK();
            plVar1 = local_60 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)*plVar1 == 0) {
              (**(code **)*local_60)(local_60);
              LOCK();
              piVar9 = (int *)((longlong)plVar3 + 0xc);
              *piVar9 = *piVar9 + -1;
              UNLOCK();
              if (*piVar9 == 0) {
                (**(code **)(*local_60 + 8))();
              }
            }
          }
        }
        plVar3 = local_50;
        if (local_50 != (longlong *)0x0) {
          LOCK();
          plVar1 = local_50 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*local_50)(local_50);
            LOCK();
            piVar9 = (int *)((longlong)plVar3 + 0xc);
            *piVar9 = *piVar9 + -1;
            UNLOCK();
            if (*piVar9 == 0) {
              (**(code **)(*local_50 + 8))();
            }
          }
        }
        plVar3 = local_40;
        if (local_40 != (longlong *)0x0) {
          LOCK();
          plVar1 = local_40 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*local_40)(local_40);
            LOCK();
            piVar9 = (int *)((longlong)plVar3 + 0xc);
            *piVar9 = *piVar9 + -1;
            UNLOCK();
            if (*piVar9 == 0) {
              (**(code **)(*local_40 + 8))();
            }
          }
        }
      }
    }
  }
  return iVar6;
}

