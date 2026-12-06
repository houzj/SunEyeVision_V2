
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_1800f6120(longlong param_1,undefined8 param_2,int param_3,longlong param_4,int *param_5)

{
  int *piVar1;
  int iVar2;
  longlong lVar3;
  int iVar4;
  longlong lVar5;
  longlong *plVar6;
  longlong lVar7;
  int iVar8;
  longlong lVar9;
  undefined1 auStack_98 [32];
  longlong local_78;
  undefined4 local_70;
  longlong local_68;
  longlong *local_60;
  longlong local_58 [4];
  
  local_58[1] = 0xfffffffffffffffe;
  local_58[2] = DAT_1802a6230 ^ (ulonglong)auStack_98;
  local_70 = 0;
  if (param_4 == 0) {
    iVar4 = -0x1fffffff;
  }
  else {
    lVar9 = *(longlong *)(param_1 + 0x30);
    lVar5 = FUN_1800202d0(param_1 + 0x30);
    if ((lVar5 == *(longlong *)(param_1 + 0x30)) ||
       (iVar4 = FUN_180020a60(param_2,lVar5 + 0x20), iVar4 < 0)) {
      local_78 = *(longlong *)(param_1 + 0x30);
      plVar6 = &local_78;
    }
    else {
      local_58[0] = lVar5;
      plVar6 = local_58;
    }
    if (*plVar6 == lVar9) {
      iVar4 = -0x1ffffcec;
    }
    else {
      FUN_1800f75f0(param_1,&local_68,param_2);
      if (local_68 == 0) {
        iVar4 = -0x1ffffffd;
      }
      else {
        iVar4 = 0;
        iVar8 = 0;
        if (0 < param_3) {
          lVar5 = 0;
          lVar9 = local_68;
          do {
            lVar7 = (longlong)iVar8 * 0x20 + param_4;
            if (iVar8 < 0) {
              iVar4 = -0x1fffffec;
              break;
            }
            lVar3 = *(longlong *)(lVar9 + 0x10);
            iVar4 = -0x1ffffcec;
            if (lVar3 == 0) break;
            iVar2 = *(int *)(lVar3 + 0x30);
            *param_5 = iVar2;
            if (iVar8 < iVar2) {
              lVar3 = *(longlong *)(*(longlong *)(lVar3 + 0x38) + 8 + lVar5);
              if (lVar7 != lVar3) {
                FUN_180006470(lVar7,lVar3,0,0xffffffffffffffff);
                lVar9 = local_68;
              }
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
            lVar5 = lVar5 + 8;
          } while (iVar8 < param_3);
        }
      }
      if (local_60 != (longlong *)0x0) {
        LOCK();
        plVar6 = local_60 + 1;
        *(int *)plVar6 = (int)*plVar6 + -1;
        UNLOCK();
        if ((int)*plVar6 == 0) {
          (**(code **)*local_60)(local_60);
          LOCK();
          piVar1 = (int *)((longlong)local_60 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*local_60 + 8))(local_60);
          }
        }
      }
    }
  }
  return iVar4;
}

