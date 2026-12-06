
void FUN_18014aa9c(longlong param_1,longlong param_2,undefined8 param_3,undefined8 param_4)

{
  int *piVar1;
  longlong *plVar2;
  longlong *plVar3;
  longlong lVar4;
  int iVar5;
  uint uVar6;
  uint uVar7;
  longlong lVar8;
  longlong lVar9;
  undefined4 auStackX_8 [2];
  
  lVar4 = *(longlong *)(param_2 + 0x10);
  *(undefined8 *)(param_1 + 0x20) = 0;
  *(longlong *)(param_1 + 0x58) = param_2;
  *(undefined4 *)(param_1 + 8) = 2;
  *(undefined8 *)(param_1 + 0x50) = param_4;
  lVar9 = -1;
  iVar5 = FUN_180152a3c(param_3,0,0);
  lVar8 = func_0x000180746094((longlong)(iVar5 * 2));
  *(longlong *)(param_2 + 0xe8) = lVar8;
  if (lVar8 == 0) {
    FUN_180149034(0xe,&UNK_1807c4840);
  }
  iVar5 = FUN_180152a3c(param_3,*(undefined8 *)(param_2 + 0xe8),
                        (ulonglong)(longlong)(iVar5 * 2) >> 1);
  if (iVar5 != 0) {
    lVar9 = FUN_18014a250(*(undefined8 *)(param_2 + 0xe8),auStackX_8);
    if (lVar9 == -1) {
      iVar5 = GetLastError();
      if ((iVar5 == 0xe7) && (iVar5 = QueueUserWorkItem(FUN_18014a9c8,param_1,0x10), iVar5 != 0)) {
        iVar5 = *(int *)(param_2 + 100);
        *(int *)(param_2 + 100) = iVar5 + 1;
        if ((iVar5 == 0) &&
           ((uVar6 = *(uint *)(param_2 + 0x38), (uVar6 & 0x40) == 0 &&
            (*(uint *)(param_2 + 0x38) = uVar6 | 0x40, (uVar6 & 0x20) != 0)))) {
          piVar1 = (int *)(*(longlong *)(param_2 + 0x10) + 0x10);
          *piVar1 = *piVar1 + 1;
        }
        plVar2 = (longlong *)(lVar4 + 0x28);
        plVar3 = (longlong *)(param_1 + 0x10);
        lVar4 = *plVar2;
        *plVar3 = lVar4;
        *(longlong **)(lVar4 + 8) = plVar3;
        *(longlong **)(param_1 + 0x18) = plVar2;
        *plVar2 = (longlong)plVar3;
        *(int *)(param_2 + 0x60) = *(int *)(param_2 + 0x60) + 1;
        return;
      }
    }
    else {
      iVar5 = FUN_18014a32c(lVar4,*(undefined8 *)(param_1 + 0x58),lVar9,auStackX_8[0]);
      if (iVar5 == 0) {
        *(undefined8 *)(param_1 + 0x20) = 0;
        goto code_r0x00018014ac0c;
      }
    }
  }
  uVar6 = GetLastError();
  if (*(longlong *)(param_2 + 0xe8) != 0) {
    func_0x00018074608e();
    *(undefined8 *)(param_2 + 0xe8) = 0;
  }
  if (lVar9 != -1) {
    CloseHandle(lVar9);
  }
  uVar7 = uVar6 & 0xffff | 0x80070000;
  if ((int)uVar6 < 1) {
    uVar7 = uVar6;
  }
  *(longlong *)(param_1 + 0x20) = (longlong)(int)uVar7;
code_r0x00018014ac0c:
  *(undefined8 *)(param_1 + 0x48) = 0;
  if (*(longlong *)(lVar4 + 0x50) == 0) {
    *(longlong *)(param_1 + 0x48) = param_1;
  }
  else {
    *(undefined8 *)(param_1 + 0x48) = *(undefined8 *)(*(longlong *)(lVar4 + 0x50) + 0x48);
    *(longlong *)(*(longlong *)(lVar4 + 0x50) + 0x48) = param_1;
  }
  *(longlong *)(lVar4 + 0x50) = param_1;
  iVar5 = *(int *)(param_2 + 100);
  *(int *)(param_2 + 0x60) = *(int *)(param_2 + 0x60) + 1;
  *(int *)(param_2 + 100) = iVar5 + 1;
  if (((iVar5 == 0) && (uVar6 = *(uint *)(param_2 + 0x38), (uVar6 & 0x40) == 0)) &&
     (*(uint *)(param_2 + 0x38) = uVar6 | 0x40, (uVar6 & 0x20) != 0)) {
    piVar1 = (int *)(*(longlong *)(param_2 + 0x10) + 0x10);
    *piVar1 = *piVar1 + 1;
  }
  plVar2 = (longlong *)(lVar4 + 0x28);
  plVar3 = (longlong *)(param_1 + 0x10);
  lVar4 = *plVar2;
  *plVar3 = lVar4;
  *(longlong **)(lVar4 + 8) = plVar3;
  *(longlong **)(param_1 + 0x18) = plVar2;
  *plVar2 = (longlong)plVar3;
  return;
}

