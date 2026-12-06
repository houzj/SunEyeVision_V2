
void FUN_1806dcca0(undefined8 param_1,longlong param_2,undefined8 param_3)

{
  longlong lVar1;
  char cVar2;
  longlong lVar3;
  undefined *puVar4;
  longlong lVar5;
  undefined8 uVar6;
  
  if ((*(char *)(*(longlong *)(param_2 + 0x78) + 0x51) != '\0') && (*(int *)(param_2 + 0x3c) != 0xb)
     ) {
    FUN_1806c8860(param_1,*(undefined8 *)(param_2 + 8),param_3,2,&UNK_1807669f8);
  }
  if ((*(char *)(*(longlong *)(param_2 + 0x78) + 0x50) != '\0') &&
     ((*(int *)(param_2 + 0x40) != 3 || (*(int *)(param_2 + 0x3c) - 9U < 4)))) {
    FUN_1806c8860(param_1,*(undefined8 *)(param_2 + 8),param_3,2,&UNK_180766a40);
  }
  if (*(longlong *)(param_2 + 0x50) != 0) {
    lVar1 = *(longlong *)(*(longlong *)(param_2 + 0x50) + 0x20);
    lVar3 = FUN_180718aa0();
    if ((lVar1 != lVar3) &&
       (*(char *)(*(longlong *)(*(longlong *)(param_2 + 0x50) + 0x20) + 0x48) != '\0')) {
      if (*(char *)(param_2 + 0x44) == '\0') {
        puVar4 = &UNK_180766ac0;
        uVar6 = 0;
      }
      else {
        if ((*(int *)(param_2 + 0x40) == 1) && (*(int *)(param_2 + 0x3c) == 0xb))
        goto code_r0x0001806dcd8e;
        puVar4 = &UNK_180766a88;
        uVar6 = 2;
      }
      FUN_1806c8860(param_1,*(undefined8 *)(param_2 + 8),param_3,uVar6,puVar4);
    }
  }
code_r0x0001806dcd8e:
  lVar1 = *(longlong *)(param_2 + 0x30);
  if (lVar1 != 0) {
    lVar3 = *(longlong *)(lVar1 + 0x90);
    lVar5 = FUN_180718a70();
    if (((lVar3 != lVar5) && (*(int *)(*(longlong *)(lVar1 + 0x90) + 0x44) == 3)) &&
       (*(longlong *)(param_2 + 0x50) != 0)) {
      lVar1 = *(longlong *)(*(longlong *)(param_2 + 0x50) + 0x10);
      if (lVar1 != 0) {
        lVar3 = *(longlong *)(lVar1 + 0x90);
        lVar5 = FUN_180718a70();
        if ((lVar3 != lVar5) && (*(int *)(*(longlong *)(lVar1 + 0x90) + 0x44) == 3))
        goto code_r0x0001806dce06;
      }
      FUN_1806c8860(param_1,*(undefined8 *)(param_2 + 8),param_3,3,&UNK_180766b00);
    }
  }
code_r0x0001806dce06:
  if ((*(int *)(param_2 + 0x3c) == 0xb) &&
     (*(char *)(*(longlong *)(*(longlong *)(param_2 + 0x68) + 0x20) + 0x4b) != '\0')) {
    cVar2 = FUN_1806dd1a0(param_1,param_2,param_3);
    if (cVar2 == '\0') {
      FUN_1806c8860(param_1,*(undefined8 *)(param_2 + 8),param_3,9,&UNK_180766bb0);
    }
  }
  return;
}

