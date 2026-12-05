
int FUN_180739850(longlong param_1,undefined8 param_2,undefined4 param_3)

{
  undefined4 uVar1;
  int iVar2;
  int iVar3;
  longlong lVar4;
  uint uVar5;
  ulonglong uVar6;
  
  iVar3 = 0;
  if ((param_1 == 0) || (*(int *)(param_1 + 0x70) == 0)) {
    iVar3 = -0x66;
  }
  else {
    uVar1 = func_0x0001807399c0(*(undefined4 *)(param_1 + 0x10104));
    *(undefined8 *)(param_1 + 0x78) = param_2;
    *(undefined4 *)(param_1 + 0x80) = param_3;
    *(undefined4 *)(param_1 + 0x10104) = uVar1;
    do {
      while( true ) {
        if (*(int *)(param_1 + 0x80) == 0) {
          return iVar3;
        }
        if (*(int *)(param_1 + 0x90) == 0) {
          iVar2 = FUN_180738340(param_1);
          *(undefined4 *)(param_1 + 0x90) = 0x10000;
          *(longlong *)(param_1 + 0x88) = param_1 + 0x100;
          if (iVar2 == -1) {
            iVar3 = -1;
          }
        }
        if (iVar3 != 0) {
          return iVar3;
        }
        if ((*(int *)(param_1 + 0xf8) == 8) && (*(int *)(param_1 + 0xfc) == 0)) break;
        uVar5 = *(uint *)(param_1 + 0x90);
        if (*(uint *)(param_1 + 0x80) < *(uint *)(param_1 + 0x90)) {
          uVar5 = *(uint *)(param_1 + 0x80);
        }
        if (uVar5 != 0) {
          uVar6 = (ulonglong)uVar5;
          lVar4 = 0;
          do {
            *(undefined1 *)(lVar4 + *(longlong *)(param_1 + 0x88)) =
                 *(undefined1 *)(lVar4 + *(longlong *)(param_1 + 0x78));
            uVar6 = uVar6 - 1;
            lVar4 = lVar4 + 1;
          } while (uVar6 != 0);
        }
        *(int *)(param_1 + 0x80) = *(int *)(param_1 + 0x80) - uVar5;
        *(int *)(param_1 + 0x90) = *(int *)(param_1 + 0x90) - uVar5;
        *(int *)(param_1 + 0x84) = *(int *)(param_1 + 0x84) + uVar5;
        *(int *)(param_1 + 0x94) = *(int *)(param_1 + 0x94) + uVar5;
        *(longlong *)(param_1 + 0x78) = *(longlong *)(param_1 + 0x78) + (ulonglong)uVar5;
        *(longlong *)(param_1 + 0x88) = *(longlong *)(param_1 + 0x88) + (ulonglong)uVar5;
        *(int *)(param_1 + 0xd4) = *(int *)(param_1 + 0xd4) + uVar5;
      }
      iVar2 = *(int *)(param_1 + 0x94);
      iVar3 = FUN_18073c830(param_1 + 0x78);
      *(int *)(param_1 + 0xd4) = *(int *)(param_1 + 0xd4) + (*(int *)(param_1 + 0x94) - iVar2);
    } while (iVar3 == 0);
  }
  return iVar3;
}

