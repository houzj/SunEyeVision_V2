
undefined8 FUN_18014e238(longlong param_1,longlong param_2)

{
  int *piVar1;
  longlong lVar2;
  longlong lVar3;
  int iVar4;
  undefined8 uVar5;
  
  lVar2 = *(longlong *)(param_1 + 0xf8);
  lVar3 = *(longlong *)(param_1 + 0x10);
  uVar5 = 0;
  if (lVar2 == 0) {
    uVar5 = 0x2733;
  }
  else {
    if (*(longlong *)(lVar2 + 0x50) != -1) {
      iVar4 = FUN_18014d618(*(undefined8 *)(param_2 + 0x10),param_2,*(longlong *)(lVar2 + 0x50),
                            (-((*(uint *)(param_1 + 0x38) & 0x1000000) != 0) & 0x15U) + 2,0);
      if (iVar4 < 0) {
        closesocket(*(undefined8 *)(lVar2 + 0x50));
        uVar5 = 0xffffffff;
      }
      else {
        *(uint *)(param_2 + 0x38) = *(uint *)(param_2 + 0x38) | 0x1000;
        *(undefined4 *)(param_2 + 200) = 0;
        *(undefined4 *)(param_2 + 0x70) = 0;
        *(undefined8 *)(param_2 + 0x88) = 0;
        *(undefined8 *)(param_2 + 0xb8) = 0;
        *(undefined8 *)(param_2 + 0xc0) = 0xffffffffffffffff;
        *(undefined8 *)(param_2 + 0xd0) = 0;
        *(uint *)(param_2 + 0x38) = *(uint *)(param_2 + 0x38) | 0x18200;
        *(undefined4 *)(param_2 + 0x70) = 0xd;
        *(longlong *)(param_2 + 0x68) = param_2;
      }
      *(undefined8 *)(param_1 + 0xf8) = *(undefined8 *)(lVar2 + 0x188);
      *(undefined8 *)(lVar2 + 0x188) = 0;
      *(undefined8 *)(lVar2 + 0x50) = 0xffffffffffffffff;
      if ((*(byte *)(param_1 + 0x38) & 1) == 0) {
        if ((*(uint *)(param_1 + 0x38) & 0x10000000) == 0) {
          FUN_18014db54(param_1,lVar2);
        }
        else {
          *(int *)(param_1 + 0xf0) = *(int *)(param_1 + 0xf0) + 1;
          if (0x1f < *(uint *)(param_1 + 0xf0)) {
            *(undefined4 *)(param_1 + 0xf0) = 0;
            FUN_18014db54(param_1,*(undefined8 *)(param_1 + 0xe8));
            *(uint *)(param_1 + 0x38) = *(uint *)(param_1 + 0x38) & 0xefffffff | 0x8000000;
          }
        }
      }
      piVar1 = (int *)(lVar3 + 0xb0);
      *piVar1 = *piVar1 + 1;
      return uVar5;
    }
    uVar5 = 0x2749;
  }
  FUN_180148494(lVar3,uVar5);
  return 0xffffffff;
}

