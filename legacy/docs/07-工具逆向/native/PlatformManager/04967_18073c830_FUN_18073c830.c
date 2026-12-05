
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

uint FUN_18073c830(longlong *param_1,uint param_2)

{
  char cVar1;
  uint uVar2;
  longlong lVar3;
  int *piVar4;
  int iVar5;
  uint uVar6;
  undefined4 uVar7;
  uint uVar8;
  undefined1 uVar9;
  ulonglong uVar10;
  int iVar11;
  ulonglong uVar12;
  
  iVar5 = func_0x00018073d5a0();
  if ((iVar5 != 0) || (5 < param_2)) {
    return 0xfffffffe;
  }
  lVar3 = param_1[5];
  if (((param_1[2] == 0) || (((int)param_1[1] != 0 && (*param_1 == 0)))) ||
     ((*(int *)(lVar3 + 8) == 0x29a && (param_2 != 4)))) {
    param_1[4] = _UNK_1807758e0;
    return 0xfffffffe;
  }
  if ((int)param_1[3] == 0) {
    param_1[4] = _UNK_1807758f8;
    return 0xfffffffb;
  }
  iVar5 = *(int *)(lVar3 + 0x40);
  uVar12 = 0;
  iVar11 = 0;
  *(uint *)(lVar3 + 0x40) = param_2;
  uVar8 = 0;
  if (*(int *)(lVar3 + 0x28) == 0) {
    if ((int)param_1[1] == 0) {
      uVar6 = uVar8;
      if (4 < iVar5) {
        uVar6 = 9;
      }
      if (4 < (int)param_2) {
        iVar11 = 9;
      }
      if (((int)(param_2 * 2 - iVar11) <= (int)(iVar5 * 2 - uVar6)) && (param_2 != 4))
      goto code_r0x00018073c92a;
    }
  }
  else {
    FUN_18073dd20(param_1);
    if ((int)param_1[3] == 0) {
      *(undefined4 *)(lVar3 + 0x40) = 0xffffffff;
      return 0;
    }
  }
  if ((*(int *)(lVar3 + 8) == 0x29a) && ((int)param_1[1] != 0)) {
code_r0x00018073c92a:
    param_1[4] = _UNK_1807758f8;
    return 0xfffffffb;
  }
  if (*(int *)(lVar3 + 8) == 0x2a) {
    func_0x00018073e000(lVar3);
    if (*(int *)(lVar3 + 0x94) != 0) {
      func_0x00018073e000();
      func_0x00018073e000();
    }
    uVar7 = func_0x00018073e130(0,0,0);
    *(undefined4 *)((longlong)param_1 + 0x4c) = uVar7;
    *(undefined4 *)(lVar3 + 8) = 0x71;
    FUN_18073dd20(param_1);
    if (*(int *)(lVar3 + 0x28) != 0) goto code_r0x00018073caf0;
  }
  if (*(int *)(lVar3 + 8) == 0x39) {
    uVar7 = func_0x0001807399c0(0,0,0);
    *(undefined4 *)((longlong)param_1 + 0x4c) = uVar7;
    *(undefined1 *)((ulonglong)*(uint *)(lVar3 + 0x28) + *(longlong *)(lVar3 + 0x10)) = 0x1f;
    *(int *)(lVar3 + 0x28) = *(int *)(lVar3 + 0x28) + 1;
    *(undefined1 *)((ulonglong)*(uint *)(lVar3 + 0x28) + *(longlong *)(lVar3 + 0x10)) = 0x8b;
    *(int *)(lVar3 + 0x28) = *(int *)(lVar3 + 0x28) + 1;
    *(undefined1 *)((ulonglong)*(uint *)(lVar3 + 0x28) + *(longlong *)(lVar3 + 0x10)) = 8;
    *(int *)(lVar3 + 0x28) = *(int *)(lVar3 + 0x28) + 1;
    piVar4 = *(int **)(lVar3 + 0x30);
    uVar9 = 0;
    if (piVar4 == (int *)0x0) {
      *(undefined1 *)((ulonglong)*(uint *)(lVar3 + 0x28) + *(longlong *)(lVar3 + 0x10)) = 0;
      *(int *)(lVar3 + 0x28) = *(int *)(lVar3 + 0x28) + 1;
      *(undefined1 *)((ulonglong)*(uint *)(lVar3 + 0x28) + *(longlong *)(lVar3 + 0x10)) = 0;
      *(int *)(lVar3 + 0x28) = *(int *)(lVar3 + 0x28) + 1;
      *(undefined1 *)((ulonglong)*(uint *)(lVar3 + 0x28) + *(longlong *)(lVar3 + 0x10)) = 0;
      *(int *)(lVar3 + 0x28) = *(int *)(lVar3 + 0x28) + 1;
      *(undefined1 *)((ulonglong)*(uint *)(lVar3 + 0x28) + *(longlong *)(lVar3 + 0x10)) = 0;
      *(int *)(lVar3 + 0x28) = *(int *)(lVar3 + 0x28) + 1;
      *(undefined1 *)((ulonglong)*(uint *)(lVar3 + 0x28) + *(longlong *)(lVar3 + 0x10)) = 0;
      *(int *)(lVar3 + 0x28) = *(int *)(lVar3 + 0x28) + 1;
      if (*(int *)(lVar3 + 0xac) == 9) {
        uVar10 = 2;
      }
      else if ((1 < *(int *)(lVar3 + 0xb0)) || (uVar10 = uVar12, *(int *)(lVar3 + 0xac) < 2)) {
        uVar10 = 4;
      }
      *(char *)((ulonglong)*(uint *)(lVar3 + 0x28) + *(longlong *)(lVar3 + 0x10)) = (char)uVar10;
      *(int *)(lVar3 + 0x28) = *(int *)(lVar3 + 0x28) + 1;
      *(undefined1 *)((ulonglong)*(uint *)(lVar3 + 0x28) + *(longlong *)(lVar3 + 0x10)) = 10;
      *(int *)(lVar3 + 0x28) = *(int *)(lVar3 + 0x28) + 1;
      *(undefined4 *)(lVar3 + 8) = 0x71;
      FUN_18073dd20(param_1);
      if (*(int *)(lVar3 + 0x28) != 0) {
code_r0x00018073caf0:
        *(undefined4 *)(lVar3 + 0x40) = 0xffffffff;
        return 0;
      }
    }
    else {
      *(byte *)((ulonglong)*(uint *)(lVar3 + 0x28) + *(longlong *)(lVar3 + 0x10)) =
           (-(*(longlong *)(piVar4 + 0xc) != 0) & 0x10U) + (-(piVar4[0xf] != 0) & 2U) +
           (-(*(longlong *)(piVar4 + 8) != 0) & 8U) + (-(*(longlong *)(piVar4 + 4) != 0) & 4U) +
           (*piVar4 != 0);
      *(int *)(lVar3 + 0x28) = *(int *)(lVar3 + 0x28) + 1;
      *(undefined1 *)((ulonglong)*(uint *)(lVar3 + 0x28) + *(longlong *)(lVar3 + 0x10)) =
           *(undefined1 *)(*(longlong *)(lVar3 + 0x30) + 4);
      *(int *)(lVar3 + 0x28) = *(int *)(lVar3 + 0x28) + 1;
      *(undefined1 *)((ulonglong)*(uint *)(lVar3 + 0x28) + *(longlong *)(lVar3 + 0x10)) =
           *(undefined1 *)(*(longlong *)(lVar3 + 0x30) + 5);
      *(int *)(lVar3 + 0x28) = *(int *)(lVar3 + 0x28) + 1;
      *(undefined1 *)((ulonglong)*(uint *)(lVar3 + 0x28) + *(longlong *)(lVar3 + 0x10)) =
           *(undefined1 *)(*(longlong *)(lVar3 + 0x30) + 6);
      *(int *)(lVar3 + 0x28) = *(int *)(lVar3 + 0x28) + 1;
      *(undefined1 *)((ulonglong)*(uint *)(lVar3 + 0x28) + *(longlong *)(lVar3 + 0x10)) =
           *(undefined1 *)(*(longlong *)(lVar3 + 0x30) + 7);
      *(int *)(lVar3 + 0x28) = *(int *)(lVar3 + 0x28) + 1;
      if (*(int *)(lVar3 + 0xac) == 9) {
        uVar9 = 2;
      }
      else if ((1 < *(int *)(lVar3 + 0xb0)) || (*(int *)(lVar3 + 0xac) < 2)) {
        uVar9 = 4;
      }
      *(undefined1 *)((ulonglong)*(uint *)(lVar3 + 0x28) + *(longlong *)(lVar3 + 0x10)) = uVar9;
      *(int *)(lVar3 + 0x28) = *(int *)(lVar3 + 0x28) + 1;
      *(undefined1 *)((ulonglong)*(uint *)(lVar3 + 0x28) + *(longlong *)(lVar3 + 0x10)) =
           *(undefined1 *)(*(longlong *)(lVar3 + 0x30) + 0xc);
      *(int *)(lVar3 + 0x28) = *(int *)(lVar3 + 0x28) + 1;
      uVar10 = (ulonglong)*(uint *)(lVar3 + 0x28);
      if (*(longlong *)(*(longlong *)(lVar3 + 0x30) + 0x10) != 0) {
        *(undefined1 *)(uVar10 + *(longlong *)(lVar3 + 0x10)) =
             *(undefined1 *)(*(longlong *)(lVar3 + 0x30) + 0x18);
        *(int *)(lVar3 + 0x28) = *(int *)(lVar3 + 0x28) + 1;
        *(undefined1 *)((ulonglong)*(uint *)(lVar3 + 0x28) + *(longlong *)(lVar3 + 0x10)) =
             *(undefined1 *)(*(longlong *)(lVar3 + 0x30) + 0x19);
        *(int *)(lVar3 + 0x28) = *(int *)(lVar3 + 0x28) + 1;
        uVar10 = (ulonglong)*(uint *)(lVar3 + 0x28);
      }
      if (*(int *)(*(longlong *)(lVar3 + 0x30) + 0x3c) != 0) {
        uVar7 = func_0x0001807399c0(*(undefined4 *)((longlong)param_1 + 0x4c),
                                    *(undefined8 *)(lVar3 + 0x10),uVar10);
        *(undefined4 *)((longlong)param_1 + 0x4c) = uVar7;
      }
      *(undefined4 *)(lVar3 + 0x38) = 0;
      *(undefined4 *)(lVar3 + 8) = 0x45;
    }
  }
  if (*(int *)(lVar3 + 8) == 0x45) {
    if (*(longlong *)(*(longlong *)(lVar3 + 0x30) + 0x10) != 0) {
      uVar6 = *(uint *)(lVar3 + 0x28);
      iVar5 = (uint)*(ushort *)(*(longlong *)(lVar3 + 0x30) + 0x18) - *(int *)(lVar3 + 0x38);
      uVar2 = uVar6;
      if (*(uint *)(lVar3 + 0x18) < uVar6 + iVar5) {
        do {
          iVar11 = *(int *)(lVar3 + 0x18) - uVar2;
          func_0x000180746604((ulonglong)uVar2 + *(longlong *)(lVar3 + 0x10),
                              (ulonglong)*(uint *)(lVar3 + 0x38) +
                              *(longlong *)(*(longlong *)(lVar3 + 0x30) + 0x10),iVar11);
          uVar2 = *(uint *)(lVar3 + 0x18);
          *(uint *)(lVar3 + 0x28) = uVar2;
          if ((*(int *)(*(longlong *)(lVar3 + 0x30) + 0x3c) != 0) && (uVar6 < uVar2)) {
            uVar7 = func_0x0001807399c0(*(undefined4 *)((longlong)param_1 + 0x4c),
                                        (ulonglong)uVar6 + *(longlong *)(lVar3 + 0x10),uVar2 - uVar6
                                       );
            *(undefined4 *)((longlong)param_1 + 0x4c) = uVar7;
          }
          *(int *)(lVar3 + 0x38) = *(int *)(lVar3 + 0x38) + iVar11;
          FUN_18073dd20(param_1);
          if (*(int *)(lVar3 + 0x28) != 0) goto code_r0x00018073d153;
          iVar5 = iVar5 - iVar11;
          uVar6 = uVar8;
          uVar2 = *(uint *)(lVar3 + 0x28);
        } while (*(uint *)(lVar3 + 0x18) < *(uint *)(lVar3 + 0x28) + iVar5);
      }
      func_0x000180746604((ulonglong)*(uint *)(lVar3 + 0x28) + *(longlong *)(lVar3 + 0x10),
                          (ulonglong)*(uint *)(lVar3 + 0x38) +
                          *(longlong *)(*(longlong *)(lVar3 + 0x30) + 0x10),iVar5);
      *(int *)(lVar3 + 0x28) = *(int *)(lVar3 + 0x28) + iVar5;
      if ((*(int *)(*(longlong *)(lVar3 + 0x30) + 0x3c) != 0) && (uVar6 < *(uint *)(lVar3 + 0x28)))
      {
        uVar7 = func_0x0001807399c0(*(undefined4 *)((longlong)param_1 + 0x4c),
                                    (ulonglong)uVar6 + *(longlong *)(lVar3 + 0x10),
                                    *(uint *)(lVar3 + 0x28) - uVar6);
        *(undefined4 *)((longlong)param_1 + 0x4c) = uVar7;
      }
      *(undefined4 *)(lVar3 + 0x38) = 0;
    }
    *(undefined4 *)(lVar3 + 8) = 0x49;
  }
  if (*(int *)(lVar3 + 8) == 0x49) {
    if (*(longlong *)(*(longlong *)(lVar3 + 0x30) + 0x20) != 0) {
      uVar10 = (ulonglong)*(uint *)(lVar3 + 0x28);
      do {
        uVar8 = *(uint *)(lVar3 + 0x28);
        if (uVar8 == *(uint *)(lVar3 + 0x18)) {
          if ((*(int *)(*(longlong *)(lVar3 + 0x30) + 0x3c) != 0) && ((uint)uVar10 < uVar8)) {
            uVar7 = func_0x0001807399c0(*(undefined4 *)((longlong)param_1 + 0x4c),
                                        uVar10 + *(longlong *)(lVar3 + 0x10),uVar8 - (uint)uVar10);
            *(undefined4 *)((longlong)param_1 + 0x4c) = uVar7;
          }
          FUN_18073dd20(param_1);
          if (*(int *)(lVar3 + 0x28) != 0) goto code_r0x00018073d153;
          uVar8 = 0;
          uVar10 = uVar12;
        }
        cVar1 = *(char *)(*(longlong *)(*(longlong *)(lVar3 + 0x30) + 0x20) +
                         (ulonglong)*(uint *)(lVar3 + 0x38));
        *(uint *)(lVar3 + 0x38) = *(uint *)(lVar3 + 0x38) + 1;
        *(char *)((ulonglong)uVar8 + *(longlong *)(lVar3 + 0x10)) = cVar1;
        *(int *)(lVar3 + 0x28) = *(int *)(lVar3 + 0x28) + 1;
      } while (cVar1 != '\0');
      if ((*(int *)(*(longlong *)(lVar3 + 0x30) + 0x3c) != 0) &&
         ((uint)uVar10 < *(uint *)(lVar3 + 0x28))) {
        uVar7 = func_0x0001807399c0(*(undefined4 *)((longlong)param_1 + 0x4c),
                                    uVar10 + *(longlong *)(lVar3 + 0x10),
                                    *(uint *)(lVar3 + 0x28) - (uint)uVar10);
        *(undefined4 *)((longlong)param_1 + 0x4c) = uVar7;
      }
      *(undefined4 *)(lVar3 + 0x38) = 0;
    }
    *(undefined4 *)(lVar3 + 8) = 0x5b;
  }
  if (*(int *)(lVar3 + 8) == 0x5b) {
    if (*(longlong *)(*(longlong *)(lVar3 + 0x30) + 0x30) != 0) {
      uVar10 = (ulonglong)*(uint *)(lVar3 + 0x28);
      do {
        uVar8 = *(uint *)(lVar3 + 0x28);
        if (uVar8 == *(uint *)(lVar3 + 0x18)) {
          if ((*(int *)(*(longlong *)(lVar3 + 0x30) + 0x3c) != 0) && ((uint)uVar10 < uVar8)) {
            uVar7 = func_0x0001807399c0(*(undefined4 *)((longlong)param_1 + 0x4c),
                                        uVar10 + *(longlong *)(lVar3 + 0x10),uVar8 - (uint)uVar10);
            *(undefined4 *)((longlong)param_1 + 0x4c) = uVar7;
          }
          FUN_18073dd20(param_1);
          if (*(int *)(lVar3 + 0x28) != 0) goto code_r0x00018073d153;
          uVar8 = 0;
          uVar10 = uVar12;
        }
        cVar1 = *(char *)(*(longlong *)(*(longlong *)(lVar3 + 0x30) + 0x30) +
                         (ulonglong)*(uint *)(lVar3 + 0x38));
        *(uint *)(lVar3 + 0x38) = *(uint *)(lVar3 + 0x38) + 1;
        *(char *)((ulonglong)uVar8 + *(longlong *)(lVar3 + 0x10)) = cVar1;
        *(int *)(lVar3 + 0x28) = *(int *)(lVar3 + 0x28) + 1;
      } while (cVar1 != '\0');
      if ((*(int *)(*(longlong *)(lVar3 + 0x30) + 0x3c) != 0) &&
         ((uint)uVar10 < *(uint *)(lVar3 + 0x28))) {
        uVar7 = func_0x0001807399c0(*(undefined4 *)((longlong)param_1 + 0x4c),
                                    uVar10 + *(longlong *)(lVar3 + 0x10),
                                    *(uint *)(lVar3 + 0x28) - (uint)uVar10);
        *(undefined4 *)((longlong)param_1 + 0x4c) = uVar7;
      }
    }
    *(undefined4 *)(lVar3 + 8) = 0x67;
  }
  if (*(int *)(lVar3 + 8) == 0x67) {
    if (*(int *)(*(longlong *)(lVar3 + 0x30) + 0x3c) == 0) {
code_r0x00018073cf28:
      *(undefined4 *)(lVar3 + 8) = 0x71;
      FUN_18073dd20(param_1);
      if (*(int *)(lVar3 + 0x28) == 0) goto code_r0x00018073cf40;
    }
    else {
      uVar8 = *(uint *)(lVar3 + 0x28);
      if (uVar8 + 2 <= *(uint *)(lVar3 + 0x18)) {
code_r0x00018073cef8:
        *(undefined1 *)((ulonglong)uVar8 + *(longlong *)(lVar3 + 0x10)) =
             *(undefined1 *)((longlong)param_1 + 0x4c);
        *(int *)(lVar3 + 0x28) = *(int *)(lVar3 + 0x28) + 1;
        *(undefined1 *)((ulonglong)*(uint *)(lVar3 + 0x28) + *(longlong *)(lVar3 + 0x10)) =
             *(undefined1 *)((longlong)param_1 + 0x4d);
        *(int *)(lVar3 + 0x28) = *(int *)(lVar3 + 0x28) + 1;
        uVar7 = func_0x0001807399c0(0,0,0);
        *(undefined4 *)((longlong)param_1 + 0x4c) = uVar7;
        goto code_r0x00018073cf28;
      }
      FUN_18073dd20(param_1);
      uVar8 = 0;
      if (*(int *)(lVar3 + 0x28) == 0) goto code_r0x00018073cef8;
    }
code_r0x00018073d153:
    *(undefined4 *)(lVar3 + 0x40) = 0xffffffff;
  }
  else {
code_r0x00018073cf40:
    if ((((int)param_1[1] != 0) || (*(int *)(lVar3 + 0x9c) != 0)) ||
       ((param_2 != 0 && (*(int *)(lVar3 + 8) != 0x29a)))) {
      if (*(int *)(lVar3 + 0xac) == 0) {
        uVar8 = FUN_18073bb10(lVar3);
      }
      else if (*(int *)(lVar3 + 0xb0) == 2) {
        uVar8 = FUN_18073d600(lVar3);
      }
      else if (*(int *)(lVar3 + 0xb0) == 3) {
        uVar8 = FUN_18073d7d0(lVar3);
      }
      else {
        uVar8 = (**(code **)(&UNK_180775818 + (longlong)*(int *)(lVar3 + 0xac) * 0x10))
                          (lVar3,param_2);
      }
      if (uVar8 - 2 < 2) {
        *(undefined4 *)(lVar3 + 8) = 0x29a;
      }
      if ((uVar8 & 0xfffffffd) == 0) {
        if ((int)param_1[3] != 0) {
          return 0;
        }
        goto code_r0x00018073d153;
      }
      if (uVar8 == 1) {
        if (param_2 == 1) {
          func_0x00018073ed80(lVar3);
        }
        else if ((param_2 != 5) && (FUN_18073f150(lVar3,0,0,0), param_2 == 3)) {
          *(undefined2 *)(*(longlong *)(lVar3 + 0x68) + (ulonglong)(*(int *)(lVar3 + 0x74) - 1) * 2)
               = 0;
          func_0x000180746610(*(undefined8 *)(lVar3 + 0x68),0,
                              (ulonglong)(*(int *)(lVar3 + 0x74) - 1) * 2);
          if (*(int *)(lVar3 + 0x9c) == 0) {
            *(undefined4 *)(lVar3 + 0x94) = 0;
            *(undefined4 *)(lVar3 + 0x84) = 0;
            *(undefined4 *)(lVar3 + 0x170c) = 0;
          }
        }
        FUN_18073dd20(param_1);
        if ((int)param_1[3] == 0) goto code_r0x00018073d153;
      }
    }
    if (param_2 == 4) {
      if (0 < *(int *)(lVar3 + 0x2c)) {
        if (*(int *)(lVar3 + 0x2c) == 2) {
          *(undefined1 *)((ulonglong)*(uint *)(lVar3 + 0x28) + *(longlong *)(lVar3 + 0x10)) =
               *(undefined1 *)((longlong)param_1 + 0x4c);
          *(int *)(lVar3 + 0x28) = *(int *)(lVar3 + 0x28) + 1;
          *(undefined1 *)((ulonglong)*(uint *)(lVar3 + 0x28) + *(longlong *)(lVar3 + 0x10)) =
               *(undefined1 *)((longlong)param_1 + 0x4d);
          *(int *)(lVar3 + 0x28) = *(int *)(lVar3 + 0x28) + 1;
          *(undefined1 *)((ulonglong)*(uint *)(lVar3 + 0x28) + *(longlong *)(lVar3 + 0x10)) =
               *(undefined1 *)((longlong)param_1 + 0x4e);
          *(int *)(lVar3 + 0x28) = *(int *)(lVar3 + 0x28) + 1;
          *(undefined1 *)((ulonglong)*(uint *)(lVar3 + 0x28) + *(longlong *)(lVar3 + 0x10)) =
               *(undefined1 *)((longlong)param_1 + 0x4f);
          *(int *)(lVar3 + 0x28) = *(int *)(lVar3 + 0x28) + 1;
          *(undefined1 *)((ulonglong)*(uint *)(lVar3 + 0x28) + *(longlong *)(lVar3 + 0x10)) =
               *(undefined1 *)((longlong)param_1 + 0xc);
          *(int *)(lVar3 + 0x28) = *(int *)(lVar3 + 0x28) + 1;
          *(undefined1 *)((ulonglong)*(uint *)(lVar3 + 0x28) + *(longlong *)(lVar3 + 0x10)) =
               *(undefined1 *)((longlong)param_1 + 0xd);
          *(int *)(lVar3 + 0x28) = *(int *)(lVar3 + 0x28) + 1;
          *(undefined1 *)((ulonglong)*(uint *)(lVar3 + 0x28) + *(longlong *)(lVar3 + 0x10)) =
               *(undefined1 *)((longlong)param_1 + 0xe);
          *(int *)(lVar3 + 0x28) = *(int *)(lVar3 + 0x28) + 1;
          *(undefined1 *)((ulonglong)*(uint *)(lVar3 + 0x28) + *(longlong *)(lVar3 + 0x10)) =
               *(undefined1 *)((longlong)param_1 + 0xf);
          *(int *)(lVar3 + 0x28) = *(int *)(lVar3 + 0x28) + 1;
        }
        else {
          func_0x00018073e000(lVar3,*(undefined2 *)((longlong)param_1 + 0x4e));
          func_0x00018073e000();
        }
        FUN_18073dd20(param_1);
        if (0 < *(int *)(lVar3 + 0x2c)) {
          *(int *)(lVar3 + 0x2c) = -*(int *)(lVar3 + 0x2c);
        }
        return (uint)(*(int *)(lVar3 + 0x28) == 0);
      }
      return 1;
    }
  }
  return 0;
}

