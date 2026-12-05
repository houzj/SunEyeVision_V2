
ulonglong FUN_180043110(longlong param_1,undefined4 param_2,char *param_3,undefined8 param_4,
                       undefined4 param_5)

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
  undefined8 in_stack_ffffffffffffffb0;
  undefined4 uVar10;
  undefined8 uVar11;
  longlong local_40;
  longlong *local_38;
  longlong local_30;
  longlong *local_28;
  longlong local_20;
  longlong *local_18;
  
  uVar10 = (undefined4)((ulonglong)in_stack_ffffffffffffffb0 >> 0x20);
  uVar11 = 0xfffffffffffffffe;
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
          FUN_180015b40(uVar8,4,"[%s@%d] Set binary data [%s] failed, closing solution now",
                        "CControlDelegate::SetBinaryData",0x315,param_3,uVar11);
        }
        return 0xe000001d;
      }
      iVar5 = _stricmp(param_3,"##ImportModuleData##");
      if (iVar5 == 0) {
        uVar9 = FUN_18005d4c0();
        return uVar9;
      }
      iVar5 = _stricmp(param_3,"DynamicInData");
      if ((iVar5 == 0) || (iVar5 = _stricmp(param_3,"DynamicOutData"), iVar5 == 0)) {
        uVar11 = FUN_18008e6f0();
        cVar4 = FUN_180110a80(uVar11,param_2);
        if (cVar4 != '\0') {
          uVar11 = FUN_18008e6f0();
          FUN_1801115d0(uVar11,&local_40,param_2);
          plVar3 = local_38;
          if (local_40 != 0) {
            uVar6 = FUN_1800a33d0(local_40,param_3,param_4,param_5);
            plVar3 = local_38;
            uVar9 = (ulonglong)uVar6;
            if (local_38 == (longlong *)0x0) {
              return uVar9;
            }
            LOCK();
            plVar1 = local_38 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)*plVar1 != 0) {
              return uVar9;
            }
            (**(code **)*local_38)(local_38);
            LOCK();
            piVar2 = (int *)((longlong)plVar3 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 != 0) {
              return uVar9;
            }
            (**(code **)(*local_38 + 8))();
            return uVar9;
          }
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
        uVar11 = FUN_18008e6f0();
        cVar4 = FUN_180108eb0(uVar11,param_2);
        if (cVar4 != '\0') {
          uVar11 = FUN_18008e6f0();
          FUN_180108f30(uVar11,&local_30,param_2);
          plVar3 = local_28;
          if (local_30 != 0) {
            uVar6 = FUN_1800e20b0(local_30,param_3,param_4,param_5);
            plVar3 = local_28;
            uVar9 = (ulonglong)uVar6;
            if (local_28 == (longlong *)0x0) {
              return uVar9;
            }
            LOCK();
            plVar1 = local_28 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)*plVar1 != 0) {
              return uVar9;
            }
            (**(code **)*local_28)(local_28);
            LOCK();
            piVar2 = (int *)((longlong)plVar3 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 != 0) {
              return uVar9;
            }
            (**(code **)(*local_28 + 8))();
            return uVar9;
          }
          if (local_28 != (longlong *)0x0) {
            LOCK();
            plVar1 = local_28 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)*plVar1 == 0) {
              (**(code **)*local_28)(local_28);
              LOCK();
              piVar2 = (int *)((longlong)plVar3 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*local_28 + 8))();
              }
            }
          }
        }
      }
      uVar11 = FUN_18008e6f0();
      FUN_18010aa90(uVar11,&local_20,param_2);
      if (local_20 == 0) {
        cVar4 = FUN_18001dbc0(4);
        if (cVar4 != '\0') {
          uVar11 = FUN_18001db50();
          FUN_180015b40(uVar11,4,"[%s@%d] Did not find the module node, moduleId=%d",
                        "CControlDelegate::SetBinaryData",0x336,CONCAT44(uVar10,param_2));
        }
        uVar9 = 0xe0000302;
      }
      else {
        if (*(longlong *)(local_20 + 0x128) == 0) {
          cVar4 = FUN_18001dbc0(4);
          if (cVar4 != '\0') {
            uVar11 = FUN_18001db50();
            FUN_180015b40(uVar11,4,
                          "[%s@%d] Find the module node, but user implemented module is null, use the cache data"
                          ,"CControlDelegate::SetBinaryData",0x33f);
          }
          uVar6 = FUN_1800b9600(local_20,param_3,param_4,param_5);
        }
        else {
          uVar6 = FUN_1800b9990(local_20,param_3,param_4,param_5);
        }
        uVar9 = (ulonglong)uVar6;
      }
      plVar3 = local_18;
      if (local_18 == (longlong *)0x0) {
        return uVar9;
      }
      LOCK();
      plVar1 = local_18 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 != 0) {
        return uVar9;
      }
      (**(code **)*local_18)(local_18);
      LOCK();
      piVar2 = (int *)((longlong)plVar3 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 != 0) {
        return uVar9;
      }
      (**(code **)(*local_18 + 8))();
      return uVar9;
    }
  }
  cVar4 = FUN_18001dbc0(4);
  if (cVar4 != '\0') {
    uVar11 = FUN_18001db50();
    FUN_180015b40(uVar11,4,"[%s@%d] param value is null","CControlDelegate::SetBinaryData",0x30f);
  }
  return 0xe0000001;
}

