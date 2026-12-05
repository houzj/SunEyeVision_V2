
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_18012dd40(undefined8 param_1,int param_2,char *param_3,undefined8 *param_4,
                 undefined4 *param_5)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  char cVar4;
  int iVar5;
  int iVar6;
  undefined8 uVar7;
  undefined8 *puVar8;
  undefined1 auStack_f8 [32];
  undefined8 *local_d8;
  undefined4 *local_d0;
  int local_c8;
  undefined4 local_b8;
  undefined4 local_b4;
  undefined8 local_b0;
  undefined8 local_a8;
  longlong local_a0;
  longlong *local_98;
  undefined8 local_90;
  undefined8 local_88;
  longlong local_78;
  ulonglong local_70;
  void *local_68 [3];
  ulonglong local_50;
  ulonglong local_48;
  
  local_90 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_f8;
  if (((param_2 == -1) || (param_4 == (undefined8 *)0x0)) || (param_5 == (undefined4 *)0x0)) {
    return -0x1fffffff;
  }
  local_70 = 7;
  iVar6 = 0;
  local_78 = 0;
  local_88._0_2_ = 0;
  uVar7 = FUN_18008e6f0();
  cVar4 = FUN_180110a80(uVar7,param_2);
  if (cVar4 == '\0') {
    uVar7 = FUN_18008e6f0();
    cVar4 = FUN_180108eb0(uVar7,param_2);
    if (cVar4 == '\0') {
      uVar7 = FUN_18008e6f0();
      FUN_18010aa90(uVar7,&local_a0,param_2);
      if (local_a0 != 0) {
        uVar7 = FUN_18008e770();
        puVar8 = (undefined8 *)FUN_1800b78e0(uVar7,local_68,param_2);
        if (&local_88 != puVar8) {
          if (7 < local_70) {
            operator_delete((void *)CONCAT62(local_88._2_6_,(undefined2)local_88));
          }
          local_70 = 7;
          local_78 = 0;
          local_88._0_2_ = 0;
          FUN_18003ee10(&local_88,puVar8);
        }
        if (7 < local_50) {
          operator_delete(local_68[0]);
        }
      }
      plVar3 = local_98;
      if (local_98 != (longlong *)0x0) {
        LOCK();
        plVar1 = local_98 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*local_98)(local_98);
          LOCK();
          piVar2 = (int *)((longlong)plVar3 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*local_98 + 8))();
          }
        }
      }
      if (local_78 == 0) {
        iVar6 = -0x1ffffcfe;
        cVar4 = FUN_18001dbc0(4);
        if (cVar4 != '\0') {
          uVar7 = FUN_18001db50();
          local_d0 = (undefined4 *)CONCAT44(local_d0._4_4_,param_2);
          local_d8 = (undefined8 *)CONCAT44(local_d8._4_4_,0xfd8);
          FUN_180015b40(uVar7,4,"[%s@%d] Can\'t find module %d",
                        "CUserModuleDelegate::GetModuleStaticIO");
        }
      }
      else {
        uVar7 = FUN_18008ee00();
        if (local_78 == 0) {
          iVar6 = -0x1fffffff;
        }
        else {
          local_a8 = 0;
          local_b0 = 0;
          local_b8 = 0;
          local_b4 = 0;
          local_d0 = &local_b4;
          local_d8 = &local_b0;
          iVar5 = FUN_1800c4ee0(uVar7,&local_88,&local_a8,&local_b8);
          iVar6 = 0;
          if (iVar5 != 0) {
            iVar6 = FUN_1800c4fd0(uVar7,&local_88);
            if (iVar6 == 0) {
              local_d0 = &local_b4;
              local_d8 = &local_b0;
              iVar6 = FUN_1800c4ee0(uVar7,&local_88,&local_a8,&local_b8);
            }
            else {
              cVar4 = FUN_18001dbc0(4);
              if (cVar4 != '\0') {
                puVar8 = &local_88;
                if (7 < local_70) {
                  puVar8 = (undefined8 *)CONCAT62(local_88._2_6_,(undefined2)local_88);
                }
                uVar7 = FUN_18001db50();
                local_d8 = (undefined8 *)CONCAT44(local_d8._4_4_,0x152);
                local_d0 = (undefined4 *)puVar8;
                FUN_180015b40(uVar7,4,"[%s@%d] Parse %s xml fail",
                              "CModulePathResolver::GetModuleStaticIO");
              }
            }
          }
          if (iVar6 == 0) {
            iVar5 = strcmp(param_3,"StaticInData");
            if (iVar5 == 0) {
              *param_4 = local_a8;
              *param_5 = local_b8;
            }
            else {
              iVar5 = strcmp(param_3,"StaticOutData");
              if (iVar5 == 0) {
                *param_4 = local_b0;
                *param_5 = local_b4;
              }
            }
            goto LAB_18012e049;
          }
        }
        cVar4 = FUN_18001dbc0(4);
        if (cVar4 != '\0') {
          uVar7 = FUN_18001db50();
          local_d0 = (undefined4 *)CONCAT44(local_d0._4_4_,param_2);
          local_d8 = (undefined8 *)CONCAT44(local_d8._4_4_,0xfd2);
          local_c8 = iVar6;
          FUN_180015b40(uVar7,4,"[%s@%d] Get module %d static io fail, nRet = %x",
                        "CUserModuleDelegate::GetModuleStaticIO");
        }
      }
      goto LAB_18012e049;
    }
  }
  *param_4 = 0;
  *param_5 = 0;
LAB_18012e049:
  if (7 < local_70) {
    operator_delete((void *)CONCAT62(local_88._2_6_,(undefined2)local_88));
  }
  return iVar6;
}

