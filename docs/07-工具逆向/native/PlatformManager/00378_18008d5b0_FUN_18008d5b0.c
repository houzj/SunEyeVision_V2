
void FUN_18008d5b0(longlong param_1,int param_2,longlong param_3)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  int iVar3;
  undefined8 uVar4;
  undefined2 uVar5;
  int iStack_1c;
  
  for (iStack_1c = 0; iStack_1c != param_2; iStack_1c = iStack_1c + 1) {
    puVar1 = (undefined8 *)(param_1 + (longlong)iStack_1c * 0x24);
    uVar4 = puVar1[1];
    puVar2 = (undefined8 *)(param_3 + 0xc + (longlong)iStack_1c * 0x1c);
    *puVar2 = *puVar1;
    puVar2[1] = uVar4;
    iVar3 = *(int *)(param_1 + 0x14 + (longlong)iStack_1c * 0x24);
    if (iVar3 == 2) {
      uVar5 = 1;
    }
    else if (iVar3 == 3) {
      uVar5 = 3;
    }
    else {
      uVar5 = 0;
    }
    *(undefined2 *)(param_3 + (longlong)iStack_1c * 0x1c + 2) = uVar5;
    *(undefined4 *)(param_3 + (longlong)iStack_1c * 0x1c + 4) =
         *(undefined4 *)(param_1 + (longlong)iStack_1c * 0x24 + 0x20);
    *(int *)(param_3 + (longlong)iStack_1c * 0x1c + 8) =
         (int)*(undefined8 *)(param_1 + (longlong)iStack_1c * 0x24 + 0x18);
    if (*(int *)(param_1 + (longlong)iStack_1c * 0x24 + 0x10) == 1) {
      *(undefined1 *)(param_3 + (longlong)iStack_1c * 0x1c + 1) = 0;
    }
    else if (*(int *)(param_1 + (longlong)iStack_1c * 0x24 + 0x10) == 2) {
      *(undefined1 *)(param_3 + (longlong)iStack_1c * 0x1c + 1) = 1;
    }
    else if (*(int *)(param_1 + (longlong)iStack_1c * 0x24 + 0x10) == 3) {
      *(undefined1 *)(param_3 + (longlong)iStack_1c * 0x1c + 1) = 2;
    }
    else {
      *(undefined1 *)(param_3 + (longlong)iStack_1c * 0x1c + 1) = 0;
    }
  }
  return;
}

