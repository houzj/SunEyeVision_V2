
int FUN_1800ca660(longlong param_1,undefined4 param_2,undefined8 param_3,longlong param_4,
                 int param_5,longlong param_6,longlong param_7)

{
  longlong *plVar1;
  undefined1 auVar2 [16];
  longlong lVar3;
  longlong lVar4;
  longlong *plVar5;
  int iVar6;
  ulonglong uVar7;
  longlong lVar8;
  int iVar9;
  int *piVar10;
  int *piVar11;
  ulonglong uVar12;
  int *piVar13;
  int *piVar14;
  longlong local_68 [2];
  int *local_58;
  longlong local_50;
  longlong *local_48;
  
  lVar4 = param_7;
  lVar3 = param_6;
  local_68[1] = 0xfffffffffffffffe;
  if ((param_6 == 0) || (param_7 == 0)) {
    iVar6 = -0x1fffffff;
  }
  else {
    param_6._0_4_ = param_2;
    FUN_18009ac40(param_1 + 8,local_68,&param_6);
    if (local_68[0] == *(longlong *)(param_1 + 8)) {
      iVar6 = -0x1ffffcec;
    }
    else {
      FUN_1800cb190(param_1,&local_50,param_2);
      if (local_50 == 0) {
        iVar6 = -0x1ffffffd;
      }
      else {
        uVar12 = (ulonglong)param_5;
        auVar2._8_8_ = 0;
        auVar2._0_8_ = uVar12;
        uVar7 = SUB168(ZEXT816(0x20) * auVar2,0);
        if (SUB168(ZEXT816(0x20) * auVar2,8) != 0) {
          uVar7 = 0xffffffffffffffff;
        }
        lVar8 = uVar7 + 8;
        if (0xfffffffffffffff7 < uVar7) {
          lVar8 = -1;
        }
        local_58 = (int *)thunk_FUN_1801e90b0(lVar8,&DAT_1802b1a11);
        piVar11 = (int *)0x0;
        piVar14 = piVar11;
        if (local_58 != (int *)0x0) {
          *local_58 = param_5;
          piVar14 = local_58 + 2;
          FUN_1801e9048(piVar14,0x20,param_5,&LAB_180006260,FUN_1800062c0);
        }
        if (piVar14 == (int *)0x0) {
          iVar6 = -0x1ffffffd;
        }
        else {
          iVar6 = FUN_1800f6120(local_50,param_3,param_5,piVar14,lVar4);
          if ((iVar6 == 0) && (0 < (longlong)uVar12)) {
            piVar13 = piVar14 + 4;
            piVar10 = piVar11;
            do {
              iVar9 = (int)*(undefined8 *)piVar13 + 1;
              if (*(int *)(lVar3 + (longlong)piVar10 * 4) < iVar9) {
                iVar6 = -0x1fffffee;
              }
              *(int *)(lVar3 + (longlong)piVar10 * 4) = iVar9;
              piVar10 = (int *)((longlong)piVar10 + 1);
              piVar13 = piVar13 + 8;
            } while ((longlong)piVar10 < (longlong)uVar12);
            if ((iVar6 == 0) && (0 < (longlong)uVar12)) {
              do {
                sprintf_s(*(char **)(param_4 + (longlong)piVar11 * 8),
                          (longlong)*(int *)(lVar3 + (longlong)piVar11 * 4),"%s");
                piVar11 = (int *)((longlong)piVar11 + 1);
              } while ((longlong)piVar11 < (longlong)uVar12);
            }
          }
          _eh_vector_destructor_iterator_(piVar14,0x20,piVar14[-2],FUN_1800062c0);
          operator_delete__(piVar14 + -2);
        }
      }
      plVar5 = local_48;
      if (local_48 != (longlong *)0x0) {
        LOCK();
        plVar1 = local_48 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*local_48)(local_48);
          LOCK();
          piVar14 = (int *)((longlong)plVar5 + 0xc);
          *piVar14 = *piVar14 + -1;
          UNLOCK();
          if (*piVar14 == 0) {
            (**(code **)(*local_48 + 8))();
          }
        }
      }
    }
  }
  return iVar6;
}

