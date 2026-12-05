
ulonglong FUN_1800434c0(longlong param_1,undefined4 param_2,char *param_3,void *param_4,int param_5,
                       undefined4 *param_6)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  char cVar4;
  int iVar5;
  uint uVar6;
  longlong lVar7;
  undefined8 uVar8;
  ulonglong uVar9;
  undefined8 in_stack_ffffffffffffff58;
  undefined4 uVar11;
  undefined4 *puVar10;
  undefined8 in_stack_ffffffffffffff60;
  undefined4 uVar12;
  undefined4 local_88 [2];
  longlong local_80;
  longlong *local_78;
  longlong local_70;
  longlong *local_68;
  longlong local_60;
  longlong *local_58;
  int *local_50;
  undefined8 local_48;
  
  uVar12 = (undefined4)((ulonglong)in_stack_ffffffffffffff60 >> 0x20);
  uVar11 = (undefined4)((ulonglong)in_stack_ffffffffffffff58 >> 0x20);
  local_48 = 0xfffffffffffffffe;
  if (param_3 != (char *)0x0) {
    lVar7 = -1;
    do {
      lVar7 = lVar7 + 1;
    } while (param_3[lVar7] != '\0');
    if (lVar7 != 0) {
      if (*(char *)(param_1 + 0x22) != '\0') {
        cVar4 = FUN_18001dbc0(4);
        if (cVar4 != '\0') {
          uVar8 = FUN_18001db50();
          FUN_180015b40(uVar8,4,"[%s@%d] Get binary data [%s] failed, closing solution now",
                        "CControlDelegate::GetBinaryData",CONCAT44(uVar11,0x357),param_3);
        }
        return 0xe000001d;
      }
      iVar5 = _stricmp(param_3,"##ExportModuleData##");
      if (iVar5 == 0) {
        memset(param_4,0,(longlong)param_5);
        uVar9 = FUN_18005dcb0();
        return uVar9;
      }
      iVar5 = _stricmp(param_3,"DynamicInData");
      if ((iVar5 == 0) || (iVar5 = _stricmp(param_3,"DynamicOutData"), iVar5 == 0)) {
        uVar8 = FUN_18008e6f0();
        cVar4 = FUN_180110a80(uVar8,param_2);
        if (cVar4 != '\0') {
          uVar8 = FUN_18008e6f0();
          FUN_1801115d0(uVar8,&local_70,param_2);
          plVar3 = local_68;
          if (local_70 != 0) {
            uVar6 = FUN_1800a3160(local_70,param_3,param_4,param_5,param_6);
            plVar3 = local_68;
            uVar9 = (ulonglong)uVar6;
            if (local_68 == (longlong *)0x0) {
              return uVar9;
            }
            LOCK();
            plVar1 = local_68 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)*plVar1 != 0) {
              return uVar9;
            }
            (**(code **)*local_68)(local_68);
            LOCK();
            piVar2 = (int *)((longlong)plVar3 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 != 0) {
              return uVar9;
            }
            (**(code **)(*local_68 + 8))();
            return uVar9;
          }
          if (local_68 != (longlong *)0x0) {
            LOCK();
            plVar1 = local_68 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)*plVar1 == 0) {
              (**(code **)*local_68)(local_68);
              LOCK();
              piVar2 = (int *)((longlong)plVar3 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*local_68 + 8))();
              }
            }
          }
        }
        uVar8 = FUN_18008e6f0();
        cVar4 = FUN_180108eb0(uVar8,param_2);
        if (cVar4 != '\0') {
          uVar8 = FUN_18008e6f0();
          FUN_180108f30(uVar8,&local_80,param_2);
          plVar3 = local_78;
          if (local_80 != 0) {
            uVar6 = FUN_1800e1f50(local_80,param_3,param_4,param_5,param_6);
            plVar3 = local_78;
            uVar9 = (ulonglong)uVar6;
            if (local_78 == (longlong *)0x0) {
              return uVar9;
            }
            LOCK();
            plVar1 = local_78 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)*plVar1 != 0) {
              return uVar9;
            }
            (**(code **)*local_78)(local_78);
            LOCK();
            piVar2 = (int *)((longlong)plVar3 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 != 0) {
              return uVar9;
            }
            (**(code **)(*local_78 + 8))();
            return uVar9;
          }
          if (local_78 != (longlong *)0x0) {
            LOCK();
            plVar1 = local_78 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)*plVar1 == 0) {
              (**(code **)*local_78)(local_78);
              LOCK();
              piVar2 = (int *)((longlong)plVar3 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*local_78 + 8))();
              }
            }
          }
        }
      }
      uVar8 = FUN_18008e6f0();
      FUN_18010aa90(uVar8,&local_60,param_2);
      if (local_60 == 0) {
        cVar4 = FUN_18001dbc0(4);
        if (cVar4 != '\0') {
          uVar8 = FUN_18001db50();
          FUN_180015b40(uVar8,4,"[%s@%d] Did not find the module node, moduleId=%d",
                        "CControlDelegate::GetBinaryData",CONCAT44(uVar11,0x379),
                        CONCAT44(uVar12,param_2));
        }
        uVar9 = 0xe0000302;
      }
      else {
        local_88[0] = 0;
        plVar3 = *(longlong **)(local_60 + 0x128);
        if (plVar3 == (longlong *)0x0) {
          cVar4 = FUN_18001dbc0(4);
          if (cVar4 != '\0') {
            uVar8 = FUN_18001db50();
            FUN_180015b40(uVar8,4,
                          "[%s@%d] Find the module node, but user implemented module is null, use the cache data"
                          ,"CControlDelegate::GetBinaryData",CONCAT44(uVar11,899));
          }
          puVar10 = local_88;
          uVar6 = FUN_1800b97f0(local_60,param_3,param_4,param_5,puVar10);
          uVar11 = (undefined4)((ulonglong)puVar10 >> 0x20);
          uVar9 = (ulonglong)uVar6;
        }
        else if (plVar3 == (longlong *)0x0) {
          uVar9 = 0xe0000318;
        }
        else {
          local_50 = (int *)(local_60 + 0x140);
          LOCK();
          *local_50 = *local_50 + 1;
          UNLOCK();
          puVar10 = local_88;
          uVar6 = (**(code **)(*plVar3 + 0x10))(plVar3,param_3,param_4,param_5,puVar10);
          uVar11 = (undefined4)((ulonglong)puVar10 >> 0x20);
          uVar9 = (ulonglong)uVar6;
          LOCK();
          *local_50 = *local_50 + -1;
          UNLOCK();
        }
        if (((int)uVar9 == -0x1fffffee) && (cVar4 = FUN_18001dbc0(4), cVar4 != '\0')) {
          uVar8 = FUN_18001db50();
          FUN_180015b40(uVar8,4,
                        "[%s@%d] Insufficient buffer size, input length = %d, required length=%d",
                        "CControlDelegate::GetBinaryData",CONCAT44(uVar11,0x390),
                        CONCAT44(uVar12,param_5),local_88[0]);
        }
        if (param_6 != (undefined4 *)0x0) {
          *param_6 = local_88[0];
        }
      }
      plVar3 = local_58;
      if (local_58 == (longlong *)0x0) {
        return uVar9;
      }
      LOCK();
      plVar1 = local_58 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 != 0) {
        return uVar9;
      }
      (**(code **)*local_58)(local_58);
      LOCK();
      piVar2 = (int *)((longlong)plVar3 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 != 0) {
        return uVar9;
      }
      (**(code **)(*local_58 + 8))();
      return uVar9;
    }
  }
  cVar4 = FUN_18001dbc0(4);
  if (cVar4 != '\0') {
    uVar8 = FUN_18001db50();
    FUN_180015b40(uVar8,4,"[%s@%d] param value is null","CControlDelegate::GetBinaryData",
                  CONCAT44(uVar11,0x351));
  }
  return 0xe0000001;
}

