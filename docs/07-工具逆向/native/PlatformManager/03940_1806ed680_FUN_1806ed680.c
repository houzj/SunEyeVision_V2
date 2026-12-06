
int FUN_1806ed680(longlong *param_1,longlong param_2,undefined8 param_3,undefined8 param_4)

{
  longlong lVar1;
  char cVar2;
  int iVar3;
  int iVar4;
  int iVar5;
  undefined8 uVar6;
  longlong *plVar7;
  longlong lVar8;
  longlong lVar9;
  undefined4 uVar10;
  
  uVar10 = 0;
  lVar8 = param_1[8];
  uVar6 = (**(code **)(*param_1 + 8))();
  iVar3 = FUN_1806f7190(uVar6);
  iVar3 = (int)lVar8 + iVar3;
  if (*(int *)((longlong)param_1 + 0x34) != -1) {
    iVar4 = FUN_18072d5b0(param_2 + *(int *)((longlong)param_1 + 0x34));
    iVar3 = iVar3 + iVar4;
  }
  lVar8 = param_1[1];
  iVar4 = 0;
  if (0 < *(int *)(lVar8 + 0x2c)) {
    lVar9 = 0;
    do {
      lVar8 = *(longlong *)(lVar8 + 0x30) + lVar9;
      if (*(int *)(lVar8 + 0x40) != 3) {
        lVar1 = *(longlong *)(lVar8 + 0x58);
        if ((lVar1 == 0) ||
           (*(int *)(*(int *)((longlong)param_1 + 0x2c) + param_2 +
                    (longlong)
                    (int)((lVar1 - *(longlong *)(*(longlong *)(lVar1 + 0x10) + 0x40)) / 0x30) * 4)
            == *(int *)(lVar8 + 0x38))) {
          if (*(int *)(&UNK_180762cf0 + (longlong)*(int *)(lVar8 + 0x3c) * 4) == 9) {
            plVar7 = (longlong *)FUN_1806e6490(param_1,param_2,lVar8,param_4,uVar10);
            lVar1 = *plVar7;
            plVar7 = (longlong *)func_0x0001806e6320(param_1,lVar8);
            if (lVar1 != *plVar7) {
              iVar5 = func_0x0001806ef6c0(lVar1);
              iVar3 = iVar3 + 0x20;
              goto code_r0x0001806ed8e6;
            }
          }
          else if ((*(int *)(&UNK_180762cf0 + (longlong)*(int *)(lVar8 + 0x3c) * 4) == 10) &&
                  (param_2 != param_1[2])) {
            plVar7 = (longlong *)FUN_1806e6490(param_1,param_2,lVar8,param_4,uVar10);
            if ((longlong *)*plVar7 != (longlong *)0x0) {
              iVar5 = (**(code **)(*(longlong *)*plVar7 + 0x98))();
              goto code_r0x0001806ed8e6;
            }
          }
        }
        goto code_r0x0001806ed8f2;
      }
      switch(*(undefined4 *)(&UNK_180762cf0 + (longlong)*(int *)(lVar8 + 0x3c) * 4)) {
      case 1:
      case 8:
        lVar8 = FUN_1806e6490(param_1,param_2,lVar8,param_4,uVar10);
        break;
      case 2:
        lVar8 = FUN_1806e6490(param_1,param_2,lVar8,param_4,uVar10);
        goto code_r0x0001806ed772;
      case 3:
        lVar8 = FUN_1806e6490(param_1,param_2,lVar8,param_4,uVar10);
        break;
      case 4:
        lVar8 = FUN_1806e6490(param_1,param_2,lVar8,param_4,uVar10);
        goto code_r0x0001806ed772;
      case 5:
        lVar8 = FUN_1806e6490(param_1,param_2,lVar8,param_4,uVar10);
code_r0x0001806ed772:
        if (*(longlong *)(lVar8 + 8) == 0) goto code_r0x0001806ed75d;
        iVar5 = *(int *)(lVar8 + 4) * 8 + 8;
        goto code_r0x0001806ed8e6;
      case 6:
        lVar8 = FUN_1806e6490(param_1,param_2,lVar8,param_4,uVar10);
        break;
      case 7:
        lVar8 = FUN_1806e6490(param_1,param_2,lVar8,param_4,uVar10);
        if (*(longlong *)(lVar8 + 8) != 0) {
          iVar5 = *(int *)(lVar8 + 4) + 8;
          goto code_r0x0001806ed8e6;
        }
        goto code_r0x0001806ed75d;
      case 9:
        uVar6 = FUN_1806e6490(param_1,param_2,lVar8,param_4,uVar10);
        iVar5 = FUN_1806e6da0(uVar6);
        goto code_r0x0001806ed8e6;
      case 10:
        cVar2 = func_0x0001806e3890(lVar8);
        if (cVar2 == '\0') {
          uVar6 = FUN_1806e6490(param_1,param_2,lVar8);
          iVar5 = FUN_1806f90e0(uVar6);
        }
        else {
          uVar6 = FUN_1806e6490(param_1,param_2,lVar8);
          iVar5 = FUN_1806fd1b0(uVar6);
        }
        goto code_r0x0001806ed8e6;
      default:
        goto code_r0x0001806ed8f2;
      }
      if (*(longlong *)(lVar8 + 8) == 0) {
code_r0x0001806ed75d:
        iVar5 = 0;
      }
      else {
        iVar5 = *(int *)(lVar8 + 4) * 4 + 8;
      }
code_r0x0001806ed8e6:
      iVar3 = iVar3 + iVar5;
code_r0x0001806ed8f2:
      lVar8 = param_1[1];
      iVar4 = iVar4 + 1;
      lVar9 = lVar9 + 0x90;
    } while (iVar4 < *(int *)(lVar8 + 0x2c));
  }
  return iVar3;
}

