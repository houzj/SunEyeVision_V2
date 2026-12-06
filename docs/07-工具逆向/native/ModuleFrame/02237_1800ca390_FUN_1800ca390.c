
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_1800ca390(longlong param_1,undefined4 param_2,undefined8 param_3,int param_4,char *param_5,
                 int param_6,int *param_7,int *param_8)

{
  longlong *plVar1;
  int *piVar2;
  longlong lVar3;
  undefined1 *puVar4;
  int iVar5;
  longlong lVar6;
  longlong *plVar7;
  int iVar8;
  undefined1 auStack_108 [32];
  undefined8 local_e8;
  undefined4 local_e0 [2];
  longlong local_d8;
  longlong *local_d0;
  int *local_c8;
  int *local_c0;
  longlong local_b8;
  longlong local_b0;
  longlong local_a8;
  longlong *local_a0;
  undefined4 local_98;
  char *local_90;
  longlong local_88 [2];
  undefined1 local_78;
  undefined7 uStack_77;
  undefined8 local_68;
  ulonglong local_60;
  ulonglong local_58;
  
  local_88[1] = 0xfffffffffffffffe;
  local_58 = DAT_1802a6230 ^ (ulonglong)auStack_108;
  local_90 = param_5;
  local_c8 = param_7;
  local_c0 = param_8;
  iVar8 = 0;
  local_98 = 0;
  if ((param_7 == (int *)0x0) || (param_8 == (int *)0x0)) {
    iVar5 = -0x1fffffff;
  }
  else {
    local_e8 = param_3;
    local_e0[0] = param_2;
    FUN_18009ac40(param_1 + 8,local_88,local_e0);
    if (local_88[0] == *(longlong *)(param_1 + 8)) {
      iVar5 = -0x1ffffcec;
    }
    else {
      FUN_1800cb190(param_1,&local_d8,param_2);
      if (local_d8 == 0) {
        iVar5 = -0x1ffffffd;
      }
      else {
        local_60 = 0xf;
        local_68 = 0;
        local_78 = 0;
        FUN_180006300(&local_78,&DAT_18021cf35,0);
        lVar3 = *(longlong *)(local_d8 + 0x30);
        lVar6 = FUN_1800202d0(local_d8 + 0x30,local_e8);
        if ((lVar6 == *(longlong *)(local_d8 + 0x30)) ||
           (iVar5 = FUN_180020a60(local_e8,lVar6 + 0x20), iVar5 < 0)) {
          local_b0 = *(longlong *)(local_d8 + 0x30);
          plVar7 = &local_b0;
        }
        else {
          local_b8 = lVar6;
          plVar7 = &local_b8;
        }
        if (*plVar7 == lVar3) {
          iVar5 = -0x1ffffcec;
        }
        else {
          FUN_1800f75f0(local_d8,&local_a8,local_e8);
          if (local_a8 == 0) {
            if (local_a0 != (longlong *)0x0) {
              LOCK();
              plVar7 = local_a0 + 1;
              *(int *)plVar7 = (int)*plVar7 + -1;
              UNLOCK();
              if ((int)*plVar7 == 0) {
                (**(code **)*local_a0)(local_a0);
                LOCK();
                piVar2 = (int *)((longlong)local_a0 + 0xc);
                *piVar2 = *piVar2 + -1;
                UNLOCK();
                if (*piVar2 == 0) {
                  (**(code **)(*local_a0 + 8))(local_a0);
                }
              }
            }
            iVar5 = -0x1ffffffd;
          }
          else {
            if (param_4 < 0) {
              iVar5 = -0x1fffffec;
            }
            else {
              lVar3 = *(longlong *)(local_a8 + 0x10);
              if (lVar3 == 0) {
                iVar5 = -0x1ffffcec;
              }
              else {
                iVar8 = *(int *)(lVar3 + 0x30);
                if (param_4 < iVar8) {
                  puVar4 = *(undefined1 **)(*(longlong *)(lVar3 + 0x38) + 8 + (longlong)param_4 * 8)
                  ;
                  if (&local_78 != puVar4) {
                    FUN_180006470(&local_78,puVar4,0,0xffffffffffffffff);
                  }
                  iVar5 = 0;
                }
                else {
                  iVar5 = -0x1fffffec;
                  if (iVar8 == 0) {
                    iVar5 = -0x1ffffcec;
                  }
                }
              }
            }
            if (local_a0 != (longlong *)0x0) {
              LOCK();
              plVar7 = local_a0 + 1;
              *(int *)plVar7 = (int)*plVar7 + -1;
              UNLOCK();
              if ((int)*plVar7 == 0) {
                (**(code **)*local_a0)(local_a0);
                LOCK();
                piVar2 = (int *)((longlong)local_a0 + 0xc);
                *piVar2 = *piVar2 + -1;
                UNLOCK();
                if (*piVar2 == 0) {
                  (**(code **)(*local_a0 + 8))(local_a0);
                }
              }
            }
            if (iVar5 == 0) {
              *local_c8 = (int)local_68 + 1;
              if (param_6 < (int)local_68 + 1) {
                iVar5 = -0x1fffffee;
              }
              else {
                sprintf_s(local_90,(longlong)param_6,"%s");
                *local_c0 = iVar8;
                iVar5 = 0;
              }
            }
          }
        }
        if (0xf < local_60) {
          operator_delete((void *)CONCAT71(uStack_77,local_78));
        }
        local_60 = 0xf;
        local_68 = 0;
        local_78 = 0;
      }
      plVar7 = local_d0;
      if (local_d0 != (longlong *)0x0) {
        LOCK();
        plVar1 = local_d0 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*local_d0)(local_d0);
          LOCK();
          piVar2 = (int *)((longlong)plVar7 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*local_d0 + 8))();
          }
        }
      }
    }
  }
  return iVar5;
}

