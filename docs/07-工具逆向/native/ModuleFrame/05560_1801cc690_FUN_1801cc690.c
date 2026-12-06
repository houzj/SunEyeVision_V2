
void FUN_1801cc690(longlong param_1,longlong param_2,undefined1 param_3)

{
  longlong lVar1;
  longlong lVar2;
  longlong lVar3;
  longlong lVar4;
  longlong lVar5;
  longlong lVar6;
  int iVar7;
  longlong lVar8;
  longlong lVar9;
  undefined8 local_res8;
  
  lVar5 = param_2 - param_1 >> 3;
  lVar2 = lVar5 - (param_2 - param_1 >> 0x3f) >> 1;
  if (0 < lVar2) {
    lVar9 = lVar2 * 2 + 2;
    do {
      local_res8 = *(undefined8 *)(param_1 + -8 + lVar2 * 8);
      lVar2 = lVar2 + -1;
      lVar9 = lVar9 + -2;
      lVar8 = lVar2;
      for (lVar3 = lVar9; lVar3 < lVar5; lVar3 = lVar3 * 2 + 2) {
        lVar4 = *(longlong *)(param_1 + lVar3 * 8);
        lVar6 = *(longlong *)(param_1 + -8 + lVar3 * 8);
        if (*(char *)(lVar4 + 0x44) == '\0') {
          lVar4 = lVar4 - *(longlong *)(*(longlong *)(lVar4 + 0x50) + 0x30);
          lVar4 = lVar4 / 0x12 + (lVar4 >> 0x3f);
          iVar7 = (int)(lVar4 >> 3) - (int)(lVar4 >> 0x3f);
        }
        else {
          if (*(longlong *)(lVar4 + 0x60) == 0) {
            lVar1 = *(longlong *)(*(longlong *)(lVar4 + 0x30) + 0x88);
          }
          else {
            lVar1 = *(longlong *)(*(longlong *)(lVar4 + 0x60) + 0x80);
          }
          iVar7 = (int)((lVar4 - lVar1) / 0x90);
        }
        if (*(char *)(lVar6 + 0x44) == '\0') {
          lVar6 = lVar6 - *(longlong *)(*(longlong *)(lVar6 + 0x50) + 0x30);
        }
        else if (*(longlong *)(lVar6 + 0x60) == 0) {
          lVar6 = lVar6 - *(longlong *)(*(longlong *)(lVar6 + 0x30) + 0x88);
        }
        else {
          lVar6 = lVar6 - *(longlong *)(*(longlong *)(lVar6 + 0x60) + 0x80);
        }
        if (iVar7 < (int)(lVar6 / 0x90)) {
          lVar3 = lVar3 + -1;
        }
        *(undefined8 *)(param_1 + lVar8 * 8) = *(undefined8 *)(param_1 + lVar3 * 8);
        lVar8 = lVar3;
      }
      if (lVar3 == lVar5) {
        *(undefined8 *)(param_1 + lVar8 * 8) = *(undefined8 *)(param_1 + -8 + lVar5 * 8);
        lVar8 = lVar5 + -1;
      }
      FUN_1801cce70(param_1,lVar8,lVar2,&local_res8,param_3);
    } while (0 < lVar2);
  }
  return;
}

