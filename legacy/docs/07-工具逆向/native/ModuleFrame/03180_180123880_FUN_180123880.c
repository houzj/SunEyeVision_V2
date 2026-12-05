
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

longlong FUN_180123880(undefined8 param_1,int *param_2,char *param_3,longlong param_4,int param_5)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  int iVar4;
  char cVar5;
  undefined8 uVar6;
  longlong lVar7;
  longlong lVar8;
  undefined1 auStack_98 [32];
  undefined4 local_78;
  longlong local_68;
  longlong *local_60;
  longlong *local_58;
  longlong *local_50;
  undefined8 local_48;
  undefined1 local_40;
  undefined7 uStack_3f;
  undefined8 local_30;
  ulonglong local_28;
  ulonglong local_20;
  
  local_48 = 0xfffffffffffffffe;
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_98;
  if (((param_2 == (int *)0x0) || (param_3 == (char *)0x0)) || (param_4 == 0)) {
    cVar5 = FUN_18001dbc0(4);
    if (cVar5 != '\0') {
      uVar6 = FUN_18001db50();
      local_78 = 0x6cb;
      FUN_180015b40(uVar6,4,"[%s@%d] Param value is null","CUserModuleDelegate::BatchSetDouble");
    }
    lVar7 = 0xe0000001;
  }
  else {
    iVar4 = *param_2;
    uVar6 = *(undefined8 *)(param_2 + 2);
    if (iVar4 == -1) {
      cVar5 = FUN_18001dbc0(4);
      if (cVar5 != '\0') {
        uVar6 = FUN_18001db50();
        local_78 = 0x6d3;
        FUN_180015b40(uVar6,4,"[%s@%d] Invalid output handle, can not find any module from it",
                      "CUserModuleDelegate::BatchSetDouble");
      }
      lVar7 = 0xe0000006;
    }
    else {
      local_28 = 0xf;
      lVar7 = 0;
      local_30 = 0;
      local_40 = 0;
      lVar8 = lVar7;
      if (*param_3 != '\0') {
        lVar8 = -1;
        do {
          lVar8 = lVar8 + 1;
        } while (param_3[lVar8] != '\0');
      }
      FUN_180006300(&local_40,param_3,lVar8);
      uVar6 = FUN_18008e7e0(uVar6);
      FUN_1800cb190(uVar6,&local_68,iVar4);
      plVar3 = local_60;
      if (local_68 == 0) {
        if (local_60 != (longlong *)0x0) {
          LOCK();
          plVar1 = local_60 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*local_60)(local_60);
            LOCK();
            piVar2 = (int *)((longlong)plVar3 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*local_60 + 8))();
            }
          }
        }
        lVar7 = 0xe0000003;
      }
      else {
        FUN_1800f7b90(local_68,&local_58,&local_40);
        if (local_58 == (longlong *)0x0) {
          if (local_50 != (longlong *)0x0) {
            LOCK();
            plVar3 = local_50 + 1;
            *(int *)plVar3 = (int)*plVar3 + -1;
            UNLOCK();
            if ((int)*plVar3 == 0) {
              (**(code **)*local_50)(local_50);
              LOCK();
              piVar2 = (int *)((longlong)local_50 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*local_50 + 8))(local_50);
              }
            }
          }
          lVar7 = 0xe0000003;
        }
        else {
          (**(code **)(*local_58 + 8))();
          lVar8 = lVar7;
          if (0 < (longlong)param_5) {
            do {
              FUN_18000fe80(local_58,*(undefined8 *)(param_4 + lVar8 * 8));
              lVar8 = lVar8 + 1;
            } while (lVar8 < param_5);
          }
          if (local_50 != (longlong *)0x0) {
            LOCK();
            plVar3 = local_50 + 1;
            *(int *)plVar3 = (int)*plVar3 + -1;
            UNLOCK();
            if ((int)*plVar3 == 0) {
              (**(code **)*local_50)(local_50);
              LOCK();
              piVar2 = (int *)((longlong)local_50 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*local_50 + 8))(local_50);
                lVar7 = 0;
              }
            }
          }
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
            piVar2 = (int *)((longlong)plVar3 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*local_60 + 8))();
            }
          }
        }
      }
      if (0xf < local_28) {
        operator_delete((void *)CONCAT71(uStack_3f,local_40));
      }
    }
  }
  return lVar7;
}

