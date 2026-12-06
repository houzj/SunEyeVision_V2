
void FUN_18071c6b0(longlong param_1,longlong param_2,longlong param_3,undefined8 param_4,
                  undefined1 param_5)

{
  longlong lVar1;
  int iVar2;
  longlong lVar3;
  longlong lVar4;
  longlong lVar5;
  longlong lVar6;
  
  lVar3 = param_2;
  while( true ) {
    lVar6 = lVar3 * 2 + 2;
    if (param_3 <= lVar6) break;
    lVar4 = *(longlong *)(param_1 + lVar6 * 8);
    lVar5 = *(longlong *)(param_1 + -8 + lVar6 * 8);
    if (*(char *)(lVar4 + 0x44) == '\0') {
      lVar4 = lVar4 - *(longlong *)(*(longlong *)(lVar4 + 0x50) + 0x30);
      lVar4 = lVar4 / 0x12 + (lVar4 >> 0x3f);
      iVar2 = (int)(lVar4 >> 3) - (int)(lVar4 >> 0x3f);
    }
    else {
      if (*(longlong *)(lVar4 + 0x60) == 0) {
        lVar1 = *(longlong *)(*(longlong *)(lVar4 + 0x30) + 0x88);
      }
      else {
        lVar1 = *(longlong *)(*(longlong *)(lVar4 + 0x60) + 0x80);
      }
      iVar2 = (int)((lVar4 - lVar1) / 0x90);
    }
    if (*(char *)(lVar5 + 0x44) == '\0') {
      lVar5 = lVar5 - *(longlong *)(*(longlong *)(lVar5 + 0x50) + 0x30);
    }
    else if (*(longlong *)(lVar5 + 0x60) == 0) {
      lVar5 = lVar5 - *(longlong *)(*(longlong *)(lVar5 + 0x30) + 0x88);
    }
    else {
      lVar5 = lVar5 - *(longlong *)(*(longlong *)(lVar5 + 0x60) + 0x80);
    }
    if (iVar2 < (int)(lVar5 / 0x90)) {
      lVar6 = lVar3 * 2 + 1;
    }
    *(undefined8 *)(param_1 + lVar3 * 8) = *(undefined8 *)(param_1 + lVar6 * 8);
    lVar3 = lVar6;
  }
  if (lVar6 == param_3) {
    *(undefined8 *)(param_1 + lVar3 * 8) = *(undefined8 *)(param_1 + -8 + param_3 * 8);
    lVar3 = param_3 + -1;
  }
  FUN_18071e930(param_1,lVar3,param_2,param_4,param_5);
  return;
}

