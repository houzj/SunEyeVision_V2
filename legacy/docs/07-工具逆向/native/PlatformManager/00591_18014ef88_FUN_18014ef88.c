
void FUN_18014ef88(undefined8 param_1,longlong param_2)

{
  int *piVar1;
  uint uVar2;
  longlong lVar3;
  bool bVar4;
  int iVar5;
  uint uVar6;
  longlong lVar7;
  longlong lVar8;
  
  bVar4 = true;
  if ((*(uint *)(param_2 + 0x38) & 0x20000) == 0) {
    if (((*(uint *)(param_2 + 0x38) & 0x40000000) != 0) && (*(longlong *)(param_2 + 0xe8) != 0)) {
      iVar5 = FUN_18014ef00();
      if (iVar5 != 0) {
        lVar8 = 0;
        lVar7 = 0x20;
        do {
          lVar3 = *(longlong *)(param_2 + 0xe8);
          if ((*(longlong *)(lVar8 + 0x50 + lVar3) != -1) &&
             (*(int *)(lVar8 + 0x20 + lVar3) == 0x103)) {
            closesocket();
            *(undefined8 *)(lVar8 + 0x50 + lVar3) = 0xffffffffffffffff;
          }
          lVar8 = lVar8 + 400;
          lVar7 = lVar7 + -1;
        } while (lVar7 != 0);
      }
    }
  }
  else if ((*(uint *)(param_2 + 0x38) & 0x40000000) == 0) {
    shutdown(*(undefined8 *)(param_2 + 0xd8),1);
  }
  else {
    iVar5 = FUN_18014ef00();
    if (iVar5 == 0) {
      bVar4 = false;
    }
  }
  uVar2 = *(uint *)(param_2 + 0x38);
  if ((uVar2 >> 8 & 1) != 0) {
    piVar1 = (int *)(param_2 + 100);
    *piVar1 = *piVar1 + -1;
    *(uint *)(param_2 + 0x38) = uVar2 & 0xfffffeff;
    if ((((*piVar1 == 0) && ((uVar2 & 1) == 0)) && ((uVar2 & 0x40) != 0)) &&
       (*(uint *)(param_2 + 0x38) = uVar2 & 0xfffffebf, (uVar2 & 0x20) != 0)) {
      piVar1 = (int *)(*(longlong *)(param_2 + 0x10) + 0x10);
      *piVar1 = *piVar1 + -1;
    }
  }
  uVar2 = *(uint *)(param_2 + 0x38);
  if ((uVar2 >> 0xb & 1) != 0) {
    piVar1 = (int *)(param_2 + 100);
    *piVar1 = *piVar1 + -1;
    *(uint *)(param_2 + 0x38) = uVar2 & 0xfffff7ff;
    if (((*piVar1 == 0) && ((uVar2 & 1) == 0)) &&
       (((uVar2 & 0x40) != 0 &&
        (*(uint *)(param_2 + 0x38) = uVar2 & 0xfffff7bf, (uVar2 & 0x20) != 0)))) {
      piVar1 = (int *)(*(longlong *)(param_2 + 0x10) + 0x10);
      *piVar1 = *piVar1 + -1;
    }
  }
  if (bVar4) {
    closesocket(*(undefined8 *)(param_2 + 0xd8));
    *(uint *)(param_2 + 0x38) = *(uint *)(param_2 + 0x38) | 0x20000000;
  }
  *(uint *)(param_2 + 0x38) = *(uint *)(param_2 + 0x38) & 0xfffe7fff;
  if (((*(byte *)(param_2 + 0x38) & 0x40) == 0) || ((*(byte *)(param_2 + 0x38) & 0x20) == 0)) {
    piVar1 = (int *)(*(longlong *)(param_2 + 0x10) + 0x10);
    *piVar1 = *piVar1 + 1;
  }
  uVar2 = *(uint *)(param_2 + 0x38);
  uVar6 = uVar2 & 0xffffffbf;
  *(uint *)(param_2 + 0x38) = uVar6 | 1;
  if ((*(int *)(param_2 + 0x60) == 0) && ((uVar2 & 4) == 0)) {
    *(uint *)(param_2 + 0x38) = uVar6 | 5;
    *(undefined8 *)(param_2 + 0x30) = *(undefined8 *)(*(longlong *)(param_2 + 0x10) + 0x58);
    *(longlong *)(*(longlong *)(param_2 + 0x10) + 0x58) = param_2;
  }
  return;
}

