
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_1801df590(longlong *param_1)

{
  longlong *plVar1;
  longlong *plVar2;
  char cVar3;
  longlong lVar4;
  longlong *plVar5;
  longlong lVar6;
  int iVar7;
  undefined1 auStack_38 [32];
  undefined4 local_18;
  ulonglong local_10;
  
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_38;
  local_18 = 0;
  plVar5 = *(longlong **)*param_1;
  if (plVar5 != (longlong *)*param_1) {
    do {
      if (*(int *)(&DAT_180210640 + (ulonglong)*(byte *)(plVar5 + 6) * 4) == 10) {
        if (*(char *)((longlong)plVar5 + 0x31) == '\0') {
          if ((*(byte *)((longlong)plVar5 + 0x32) & 0xf) == 0) {
            if ((*(byte *)((longlong)plVar5 + 0x32) & 0xf0) == 0) {
              cVar3 = (**(code **)(*(longlong *)plVar5[5] + 0x38))();
            }
            else {
              cVar3 = (**(code **)(*(longlong *)plVar5[5] + 0x40))();
            }
            if (cVar3 == '\0') {
              return 0;
            }
          }
        }
        else {
          lVar4 = plVar5[5];
          iVar7 = 0;
          if (0 < *(int *)(lVar4 + 8)) {
            lVar6 = 0;
            do {
              cVar3 = (**(code **)(**(longlong **)(*(longlong *)(lVar4 + 0x10) + 8 + lVar6) + 0x38))
                                ();
              if (cVar3 == '\0') {
                return 0;
              }
              lVar4 = plVar5[5];
              iVar7 = iVar7 + 1;
              lVar6 = lVar6 + 8;
            } while (iVar7 < *(int *)(lVar4 + 8));
          }
        }
      }
      if (*(char *)((longlong)plVar5 + 0x19) == '\0') {
        plVar1 = (longlong *)plVar5[2];
        if (*(char *)((longlong)plVar1 + 0x19) == '\0') {
          cVar3 = *(char *)(*plVar1 + 0x19);
          plVar5 = plVar1;
          plVar1 = (longlong *)*plVar1;
          while (cVar3 == '\0') {
            cVar3 = *(char *)(*plVar1 + 0x19);
            plVar5 = plVar1;
            plVar1 = (longlong *)*plVar1;
          }
        }
        else {
          cVar3 = *(char *)(plVar5[1] + 0x19);
          plVar2 = (longlong *)plVar5[1];
          plVar1 = plVar5;
          while ((plVar5 = plVar2, cVar3 == '\0' && (plVar1 == (longlong *)plVar5[2]))) {
            cVar3 = *(char *)(plVar5[1] + 0x19);
            plVar2 = (longlong *)plVar5[1];
            plVar1 = plVar5;
          }
        }
      }
    } while (plVar5 != (longlong *)*param_1);
  }
  return 1;
}

