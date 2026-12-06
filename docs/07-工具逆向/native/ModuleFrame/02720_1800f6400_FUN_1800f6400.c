
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_1800f6400(longlong *param_1,undefined8 param_2,int param_3,undefined4 *param_4,int *param_5)

{
  int *piVar1;
  int iVar2;
  longlong lVar3;
  int iVar4;
  longlong lVar5;
  longlong *plVar6;
  longlong lVar7;
  int iVar8;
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
  local_70 = 0;
  if (param_4 == (undefined4 *)0x0) {
    iVar4 = -0x1fffffff;
  }
  else {
    lVar7 = *param_1;
    lVar5 = FUN_1800202d0();
    if ((lVar5 == *param_1) || (iVar4 = FUN_180020a60(param_2,lVar5 + 0x20), iVar4 < 0)) {
      local_78 = *param_1;
      plVar6 = &local_78;
    }
    else {
      local_68 = lVar5;
      plVar6 = &local_68;
    }
    if (*plVar6 == lVar7) {
      iVar4 = -0x1ffffcec;
    }
    else {
      FUN_1800f7840(param_1);
      if (local_60 == 0) {
        iVar4 = -0x1ffffffd;
      }
      else {
        iVar4 = 0;
        iVar8 = 0;
        lVar7 = 0;
        if (0 < param_3) {
          lVar5 = 8 - (longlong)param_4;
          do {
            if (lVar7 < 0) {
              iVar4 = -0x1fffffec;
              break;
            }
            lVar3 = *(longlong *)(local_60 + 0x10);
            iVar4 = -0x1ffffcec;
            if (lVar3 == 0) break;
            iVar2 = *(int *)(lVar3 + 0x68);
            *param_5 = iVar2;
            if (iVar8 < iVar2) {
              *param_4 = *(undefined4 *)(*(longlong *)(lVar3 + 0x70) + lVar5 + (longlong)param_4);
              iVar4 = 0;
            }
            else {
              iVar4 = -0x1fffffec;
              if (iVar2 == 0) {
                iVar4 = -0x1ffffcec;
              }
              if (iVar4 != 0) break;
            }
            iVar8 = iVar8 + 1;
            lVar7 = lVar7 + 1;
            param_4 = param_4 + 1;
          } while (lVar7 < param_3);
        }
      }
      if (local_58 != (longlong *)0x0) {
        LOCK();
        plVar6 = local_58 + 1;
        *(int *)plVar6 = (int)*plVar6 + -1;
        UNLOCK();
        if ((int)*plVar6 == 0) {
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
    }
  }
  return iVar4;
}

