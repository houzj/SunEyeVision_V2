
undefined8 FUN_18014d3f8(longlong param_1,undefined8 param_2,undefined8 param_3)

{
  int *piVar1;
  uint uVar2;
  int iVar3;
  longlong lVar4;
  undefined4 uVar5;
  longlong lVar6;
  undefined8 uVar7;
  
  if ((*(uint *)(param_1 + 0x38) & 0x100) == 0) {
    if ((*(uint *)(param_1 + 0x38) & 0x8000) != 0) {
      if (*(int *)(param_1 + 0x18) == 7) {
        iVar3 = *(int *)(param_1 + 100);
        *(uint *)(param_1 + 0x38) = *(uint *)(param_1 + 0x38) | 0x100;
        uVar2 = *(uint *)(param_1 + 0x38);
        lVar4 = *(longlong *)(param_1 + 0x10);
        *(int *)(param_1 + 100) = iVar3 + 1;
        if (((iVar3 == 0) && ((uVar2 & 0x40) == 0)) &&
           (*(uint *)(param_1 + 0x38) = uVar2 | 0x40, (uVar2 & 0x20) != 0)) {
          piVar1 = (int *)(lVar4 + 0x10);
          *piVar1 = *piVar1 + 1;
        }
        *(undefined8 *)(param_1 + 0x50) = param_3;
        *(undefined8 *)(param_1 + 0x58) = 0;
        *(undefined8 *)(param_1 + 0x48) = param_2;
        if ((*(uint *)(param_1 + 0x38) & 0x20000) == 0) {
          FUN_18014bc44(lVar4,param_1);
        }
        return 0;
      }
      if (*(int *)(param_1 + 0x18) != 0xc) {
        if (*(int *)(param_1 + 0x18) != 0xe) {
          return 0xffffffff;
        }
        uVar2 = *(uint *)(param_1 + 0x38);
        lVar4 = *(longlong *)(param_1 + 0x10);
        if ((uVar2 >> 0x18 & 1) == 0) {
          FUN_180148670(lVar4,0x12);
          uVar7 = 0xffffffff;
        }
        else {
          *(uint *)(param_1 + 0x38) = uVar2 | 0x100;
          iVar3 = *(int *)(param_1 + 100);
          *(int *)(param_1 + 100) = iVar3 + 1;
          if (((iVar3 == 0) && ((uVar2 & 0x40) == 0)) &&
             (*(uint *)(param_1 + 0x38) = uVar2 | 0x140, (uVar2 & 0x20) != 0)) {
            *(int *)(lVar4 + 0x10) = *(int *)(lVar4 + 0x10) + 1;
          }
          *(undefined8 *)(param_1 + 0x50) = param_3;
          *(undefined8 *)(param_1 + 0x48) = param_2;
          if ((*(uint *)(param_1 + 0x38) & 0x20000) == 0) {
            if (*(char *)(param_1 + 0x109) == '\0') {
              func_0x00018014ffa0(lVar4);
            }
            else {
              *(undefined8 *)(param_1 + 0x88) = 0;
              lVar6 = *(longlong *)(param_1 + 0x10);
              lVar4 = param_1 + 0x68;
              *(undefined8 *)(param_1 + 0xb0) = 0;
              if (*(longlong *)(lVar6 + 0x50) == 0) {
                *(longlong *)(param_1 + 0xb0) = lVar4;
              }
              else {
                *(undefined8 *)(param_1 + 0xb0) =
                     *(undefined8 *)(*(longlong *)(lVar6 + 0x50) + 0x48);
                *(longlong *)(*(longlong *)(lVar6 + 0x50) + 0x48) = lVar4;
              }
              *(longlong *)(lVar6 + 0x50) = lVar4;
            }
          }
          uVar7 = 0;
        }
        return uVar7;
      }
      *(uint *)(param_1 + 0x38) = *(uint *)(param_1 + 0x38) | 0x100;
      lVar4 = *(longlong *)(param_1 + 0x10);
      uVar2 = *(uint *)(param_1 + 0x38);
      *(undefined8 *)(param_1 + 0x48) = param_2;
      iVar3 = *(int *)(param_1 + 100);
      *(undefined8 *)(param_1 + 0x50) = param_3;
      *(int *)(param_1 + 100) = iVar3 + 1;
      if (((iVar3 == 0) && ((uVar2 & 0x40) == 0)) &&
         (*(uint *)(param_1 + 0x38) = uVar2 | 0x40, (uVar2 & 0x20) != 0)) {
        piVar1 = (int *)(lVar4 + 0x10);
        *piVar1 = *piVar1 + 1;
      }
      if ((*(uint *)(param_1 + 0x38) & 0x20000) == 0) {
        if (((*(uint *)(param_1 + 0x38) & 0x100000) != 0) && (*(longlong *)(param_1 + 0xb8) == 0)) {
          lVar6 = CreateEventA(0,0,0,0);
          *(longlong *)(param_1 + 0xb8) = lVar6;
          if (lVar6 == 0) {
            uVar5 = GetLastError();
            FUN_180149034(uVar5,&UNK_1807c48f0);
          }
        }
        FUN_18014de18(lVar4,param_1);
      }
      return 0;
    }
    uVar7 = 0x1f;
  }
  else {
    uVar7 = 8;
  }
  FUN_180148670(*(undefined8 *)(param_1 + 0x10),uVar7);
  return 0xffffffff;
}

