
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1807317f0(longlong *param_1)

{
  longlong *plVar1;
  longlong *plVar2;
  char cVar3;
  longlong lVar4;
  longlong *plVar5;
  longlong lVar6;
  int iVar7;
  undefined1 auStack_38 [32];
  undefined4 uStack_18;
  ulonglong uStack_10;
  
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_38;
  uStack_18 = 0;
  plVar5 = *(longlong **)*param_1;
  if (plVar5 != (longlong *)*param_1) {
    do {
      if (*(int *)(&UNK_180769320 + (ulonglong)*(byte *)(plVar5 + 6) * 4) == 10) {
        if (*(char *)((longlong)plVar5 + 0x31) == '\0') {
          if ((*(byte *)((longlong)plVar5 + 0x32) & 0xf) == 0) {
            if ((*(byte *)((longlong)plVar5 + 0x32) & 0xf0) == 0) {
              cVar3 = (**(code **)(*(longlong *)plVar5[5] + 0x38))();
            }
            else {
              cVar3 = (**(code **)(*(longlong *)plVar5[5] + 0x40))();
            }
            if (cVar3 == '\0') break;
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
              if (cVar3 == '\0') goto code_r0x000180731909;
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
code_r0x000180731909:
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_38);
  return;
}

