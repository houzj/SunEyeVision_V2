
void FUN_1801cce70(longlong param_1,longlong param_2,longlong param_3,longlong *param_4)

{
  longlong lVar1;
  int iVar2;
  longlong lVar3;
  longlong lVar4;
  longlong lVar5;
  
  if (param_2 <= param_3) {
    *(longlong *)(param_1 + param_2 * 8) = *param_4;
    return;
  }
  do {
    lVar5 = (param_2 + -1) / 2;
    lVar1 = *(longlong *)(param_1 + lVar5 * 8);
    lVar4 = *param_4;
    if (*(char *)(lVar1 + 0x44) == '\0') {
      lVar3 = lVar1 - *(longlong *)(*(longlong *)(lVar1 + 0x50) + 0x30);
      lVar3 = lVar3 / 0x12 + (lVar3 >> 0x3f);
      iVar2 = (int)(lVar3 >> 3) - (int)(lVar3 >> 0x3f);
    }
    else {
      if (*(longlong *)(lVar1 + 0x60) == 0) {
        lVar3 = *(longlong *)(*(longlong *)(lVar1 + 0x30) + 0x88);
      }
      else {
        lVar3 = *(longlong *)(*(longlong *)(lVar1 + 0x60) + 0x80);
      }
      iVar2 = (int)((lVar1 - lVar3) / 0x90);
    }
    if (*(char *)(lVar4 + 0x44) == '\0') {
      lVar4 = lVar4 - *(longlong *)(*(longlong *)(lVar4 + 0x50) + 0x30);
    }
    else if (*(longlong *)(lVar4 + 0x60) == 0) {
      lVar4 = lVar4 - *(longlong *)(*(longlong *)(lVar4 + 0x30) + 0x88);
    }
    else {
      lVar4 = lVar4 - *(longlong *)(*(longlong *)(lVar4 + 0x60) + 0x80);
    }
  } while ((iVar2 < (int)(lVar4 / 0x90)) &&
          (*(longlong *)(param_1 + param_2 * 8) = lVar1, param_2 = lVar5, param_3 < lVar5));
  *(longlong *)(param_1 + param_2 * 8) = *param_4;
  return;
}

