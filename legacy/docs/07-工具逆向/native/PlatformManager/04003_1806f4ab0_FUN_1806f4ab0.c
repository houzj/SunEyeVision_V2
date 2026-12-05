
ulonglong FUN_1806f4ab0(longlong *param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  longlong lVar1;
  char cVar2;
  int iVar3;
  longlong *plVar4;
  ulonglong uVar5;
  longlong *plVar6;
  longlong lVar7;
  int iVar8;
  int iVar9;
  longlong lVar10;
  undefined1 auStack_50 [16];
  longlong lStack_40;
  longlong lStack_38;
  undefined8 uStack_30;
  
  plVar4 = (longlong *)
           (**(code **)(*param_1 + 0xb0))(param_1,auStack_50,param_3,param_4,0xfffffffffffffffe);
  lVar7 = *plVar4;
  plVar4 = (longlong *)(**(code **)(*param_1 + 0xa8))(param_1);
  iVar8 = 0;
  if (0 < *(int *)(lVar7 + 0x2c)) {
    lVar10 = 0;
    do {
      if ((*(int *)(lVar10 + 0x40 + *(longlong *)(lVar7 + 0x30)) == 2) &&
         (uVar5 = (**(code **)(*plVar4 + 0x20))
                            (plVar4,param_1,(longlong)iVar8 * 0x90 + *(longlong *)(lVar7 + 0x30)),
         (char)uVar5 == '\0')) {
        return uVar5 & 0xffffffffffffff00;
      }
      iVar8 = iVar8 + 1;
      lVar10 = lVar10 + 0x90;
    } while (iVar8 < *(int *)(lVar7 + 0x2c));
  }
  lStack_40 = 0;
  lStack_38 = 0;
  uStack_30 = 0;
  (**(code **)(*plVar4 + 0x78))(plVar4,param_1,&lStack_40);
  iVar8 = 0;
  lVar7 = lStack_40;
  if (lStack_38 - lStack_40 >> 3 != 0) {
    lVar10 = 0;
    do {
      lVar1 = *(longlong *)(lVar10 + lVar7);
      if (*(int *)(&UNK_180762cf0 + (longlong)*(int *)(lVar1 + 0x3c) * 4) == 10) {
        if (*(int *)(lVar1 + 0x40) == 3) {
          iVar3 = (**(code **)(*plVar4 + 0x28))();
          iVar9 = 0;
          lVar7 = lStack_40;
          if (0 < iVar3) {
            do {
              plVar6 = (longlong *)(**(code **)(*plVar4 + 0x198))(plVar4,param_1,lVar1);
              cVar2 = (**(code **)(*plVar6 + 0x38))(plVar6);
              if (cVar2 == '\0') goto code_r0x0001806f4c25;
              iVar9 = iVar9 + 1;
              lVar7 = lStack_40;
            } while (iVar9 < iVar3);
          }
        }
        else {
          plVar6 = (longlong *)(**(code **)(*plVar4 + 0xd0))(plVar4,param_1,lVar1,0);
          cVar2 = (**(code **)(*plVar6 + 0x38))(plVar6);
          lVar7 = lStack_40;
          if (cVar2 == '\0') {
code_r0x0001806f4c25:
            uVar5 = 0;
            lVar7 = lStack_40;
            goto code_r0x0001806f4c30;
          }
        }
      }
      iVar8 = iVar8 + 1;
      lVar10 = lVar10 + 8;
    } while ((ulonglong)(longlong)iVar8 < (ulonglong)(lStack_38 - lVar7 >> 3));
  }
  uVar5 = 1;
code_r0x0001806f4c30:
  if (lVar7 != 0) {
    func_0x000180745cac(lVar7);
  }
  return uVar5;
}

