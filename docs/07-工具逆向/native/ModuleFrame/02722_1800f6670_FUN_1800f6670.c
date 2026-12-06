
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_1800f6670(longlong param_1,undefined8 param_2,int param_3,longlong param_4,int *param_5)

{
  int *piVar1;
  int iVar2;
  int iVar3;
  longlong lVar4;
  longlong *plVar5;
  int iVar6;
  longlong lVar7;
  undefined4 *puVar8;
  int iVar9;
  longlong lVar10;
  undefined1 auStack_98 [32];
  longlong local_78;
  undefined4 local_70;
  longlong local_68;
  longlong local_60;
  longlong *local_58;
  undefined8 local_50;
  ulonglong local_48;
  
  local_50 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_98;
  lVar10 = (longlong)param_3;
  local_70 = 0;
  if (param_4 == 0) {
    return -0x1fffffff;
  }
  lVar7 = *(longlong *)(param_1 + 0x10);
  lVar4 = FUN_1800202d0(param_1 + 0x10);
  if ((lVar4 == *(longlong *)(param_1 + 0x10)) ||
     (iVar3 = FUN_180020a60(param_2,lVar4 + 0x20), iVar3 < 0)) {
    local_78 = *(longlong *)(param_1 + 0x10);
    plVar5 = &local_78;
  }
  else {
    local_68 = lVar4;
    plVar5 = &local_68;
  }
  if (*plVar5 == lVar7) {
    return -0x1ffffcec;
  }
  FUN_1800f79e0(param_1);
  if (local_60 == 0) {
    iVar3 = -0x1ffffffd;
  }
  else {
    iVar3 = 0;
    iVar6 = 0;
    lVar7 = 0;
    iVar9 = -0x1ffffcec;
    if (3 < lVar10) {
      puVar8 = (undefined4 *)(param_4 + 8);
      do {
        if (lVar7 < 0) goto LAB_1800f6921;
        lVar4 = *(longlong *)(local_60 + 0x10);
        iVar3 = iVar9;
        if (lVar4 == 0) goto LAB_1800f6926;
        iVar2 = *(int *)(lVar4 + 0x40);
        *param_5 = iVar2;
        if (iVar6 < iVar2) {
          puVar8[-2] = *(undefined4 *)((*(longlong *)(lVar4 + 0x48) - param_4) + (longlong)puVar8);
        }
        else {
          iVar3 = -0x1fffffec;
          if (iVar2 == 0) {
            iVar3 = iVar9;
          }
          if (iVar3 != 0) goto LAB_1800f6926;
        }
        if (lVar7 + 1 < 0) goto LAB_1800f6921;
        lVar4 = *(longlong *)(local_60 + 0x10);
        iVar3 = iVar9;
        if (lVar4 == 0) goto LAB_1800f6926;
        iVar2 = *(int *)(lVar4 + 0x40);
        *param_5 = iVar2;
        if (iVar6 + 1 < iVar2) {
          puVar8[-1] = *(undefined4 *)
                        (*(longlong *)(lVar4 + 0x48) + (4 - param_4) + (longlong)puVar8);
        }
        else {
          iVar3 = -0x1fffffec;
          if (iVar2 == 0) {
            iVar3 = iVar9;
          }
          if (iVar3 != 0) goto LAB_1800f6926;
        }
        if (lVar7 < -2) goto LAB_1800f6921;
        lVar4 = *(longlong *)(local_60 + 0x10);
        iVar3 = iVar9;
        if (lVar4 == 0) goto LAB_1800f6926;
        iVar2 = *(int *)(lVar4 + 0x40);
        *param_5 = iVar2;
        if (iVar6 + 2 < iVar2) {
          *puVar8 = *(undefined4 *)(*(longlong *)(lVar4 + 0x48) + (8 - param_4) + (longlong)puVar8);
        }
        else {
          iVar3 = -0x1fffffec;
          if (iVar2 == 0) {
            iVar3 = iVar9;
          }
          if (iVar3 != 0) goto LAB_1800f6926;
        }
        if (lVar7 + 3 < 0) goto LAB_1800f6921;
        lVar4 = *(longlong *)(local_60 + 0x10);
        iVar3 = iVar9;
        if (lVar4 == 0) goto LAB_1800f6926;
        iVar2 = *(int *)(lVar4 + 0x40);
        *param_5 = iVar2;
        if (iVar6 + 3 < iVar2) {
          puVar8[1] = *(undefined4 *)
                       (*(longlong *)(lVar4 + 0x48) + (0xc - param_4) + (longlong)puVar8);
          iVar3 = 0;
        }
        else {
          iVar3 = -0x1fffffec;
          if (iVar2 == 0) {
            iVar3 = iVar9;
          }
          if (iVar3 != 0) goto LAB_1800f6926;
        }
        iVar6 = iVar6 + 4;
        lVar7 = lVar7 + 4;
        puVar8 = puVar8 + 4;
      } while (lVar7 < lVar10 + -3);
    }
    if (lVar7 < lVar10) {
      puVar8 = (undefined4 *)(lVar7 * 4 + param_4);
      do {
        if (lVar7 < 0) goto LAB_1800f6921;
        lVar4 = *(longlong *)(local_60 + 0x10);
        iVar3 = iVar9;
        if (lVar4 == 0) break;
        iVar2 = *(int *)(lVar4 + 0x40);
        *param_5 = iVar2;
        if (iVar6 < iVar2) {
          *puVar8 = *(undefined4 *)((longlong)puVar8 + (8 - param_4) + *(longlong *)(lVar4 + 0x48));
          iVar3 = 0;
        }
        else {
          iVar3 = -0x1fffffec;
          if (iVar2 == 0) {
            iVar3 = iVar9;
          }
          if (iVar3 != 0) break;
        }
        iVar6 = iVar6 + 1;
        lVar7 = lVar7 + 1;
        puVar8 = puVar8 + 1;
      } while (lVar7 < lVar10);
    }
  }
LAB_1800f6926:
  if (local_58 != (longlong *)0x0) {
    LOCK();
    plVar5 = local_58 + 1;
    *(int *)plVar5 = (int)*plVar5 + -1;
    UNLOCK();
    if ((int)*plVar5 == 0) {
      (**(code **)*local_58)(local_58);
      LOCK();
      piVar1 = (int *)((longlong)local_58 + 0xc);
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (*piVar1 == 0) {
        (**(code **)(*local_58 + 8))(local_58);
      }
    }
  }
  return iVar3;
LAB_1800f6921:
  iVar3 = -0x1fffffec;
  goto LAB_1800f6926;
}

