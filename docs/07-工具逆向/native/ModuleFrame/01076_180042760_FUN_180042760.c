
int FUN_180042760(longlong param_1,undefined4 param_2,int *param_3)

{
  longlong *plVar1;
  uint *puVar2;
  longlong *plVar3;
  char cVar4;
  int iVar5;
  int iVar6;
  undefined8 uVar7;
  ulonglong uVar8;
  longlong lVar9;
  int *piVar10;
  int iVar11;
  undefined8 in_stack_ffffffffffffffa0;
  undefined4 uVar12;
  longlong local_40;
  longlong *local_38;
  
  uVar12 = (undefined4)((ulonglong)in_stack_ffffffffffffffa0 >> 0x20);
  if (param_3 == (int *)0x0) {
    cVar4 = FUN_18001dbc0(4);
    if (cVar4 != '\0') {
      uVar7 = FUN_18001db50();
      FUN_180015b40(uVar7,4,"[%s@%d] param value list is null","CControlDelegate::SetModuleParam",
                    0x262);
    }
    iVar5 = -0x1fffffff;
  }
  else if (*(char *)(param_1 + 0x22) == '\0') {
    if ((DAT_1802b2888 & 1) == 0) {
      DAT_1802b2888 = DAT_1802b2888 | 1;
      FUN_180108350();
      atexit(thunk_FUN_180108610);
    }
    FUN_18010aa90(&DAT_1802b2890,&local_40,param_2);
    if (local_40 == 0) {
      uVar7 = FUN_18008e6f0();
      cVar4 = FUN_180110a00(uVar7,param_2);
      if (cVar4 == '\0') {
        uVar7 = FUN_18008e6f0();
        cVar4 = FUN_180110a80(uVar7,param_2);
        if (cVar4 == '\0') {
          cVar4 = FUN_18001dbc0(4);
          if (cVar4 != '\0') {
            uVar7 = FUN_18001db50();
            FUN_180015b40(uVar7,4,"[%s@%d] Did not find the module node, moduleId=%d",
                          "CControlDelegate::SetModuleParam",0x279,CONCAT44(uVar12,param_2));
          }
          iVar5 = -0x1ffffcfe;
        }
        else {
          iVar5 = FUN_180057a40();
        }
      }
      else {
        iVar5 = FUN_180057550();
      }
    }
    else {
      iVar5 = 0;
      lVar9 = local_40;
      iVar11 = iVar5;
      if (0 < *param_3) {
        do {
          if (0xff < iVar11) break;
          piVar10 = param_3 + (longlong)iVar11 * 0x161 + 1;
          cVar4 = FUN_18001dbc0(1);
          if (cVar4 != '\0') {
            uVar7 = FUN_18001db50();
            FUN_180015b40(uVar7,1,"[%s@%d] Set %s = %s","CControlDelegate::SetModuleParam",0x28c,
                          piVar10,piVar10 + 0x41);
          }
          uVar8 = 0xffffffffffffffff;
          do {
            uVar8 = uVar8 + 1;
          } while (*(char *)((longlong)(piVar10 + 0x41) + uVar8) != '\0');
          plVar3 = *(longlong **)(lVar9 + 0x128);
          if (plVar3 == (longlong *)0x0) {
            iVar6 = -0x1ffffce8;
LAB_1800429cd:
            cVar4 = FUN_18001dbc0(4,uVar8);
            iVar5 = iVar6;
            if (cVar4 != '\0') {
              uVar7 = FUN_18001db50();
              FUN_180015b40(uVar7,4,"[%s@%d] Error occurred, paramName=%s",
                            "CControlDelegate::SetModuleParam",0x291,piVar10);
            }
          }
          else {
            puVar2 = (uint *)(lVar9 + 0x140);
            LOCK();
            *puVar2 = *puVar2 + 1;
            UNLOCK();
            iVar6 = (**(code **)(*plVar3 + 0x18))(plVar3,piVar10,piVar10 + 0x41,uVar8 & 0xffffffff);
            LOCK();
            uVar8 = (ulonglong)*puVar2;
            *puVar2 = *puVar2 - 1;
            UNLOCK();
            lVar9 = local_40;
            if (iVar6 != 0) goto LAB_1800429cd;
          }
          iVar11 = iVar11 + 1;
        } while (iVar11 < *param_3);
      }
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
        piVar10 = (int *)((longlong)plVar3 + 0xc);
        *piVar10 = *piVar10 + -1;
        UNLOCK();
        if (*piVar10 == 0) {
          (**(code **)(*local_38 + 8))();
        }
      }
    }
  }
  else {
    cVar4 = FUN_18001dbc0(4);
    if (cVar4 != '\0') {
      uVar7 = FUN_18001db50();
      FUN_180015b40(uVar7,4,"[%s@%d] Set module param failed, closing solution now",
                    "CControlDelegate::SetModuleParam",0x268);
    }
    iVar5 = -0x1fffffe3;
  }
  return iVar5;
}

