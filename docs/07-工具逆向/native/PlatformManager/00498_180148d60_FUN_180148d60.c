
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180148d60(longlong param_1,int param_2)

{
  undefined8 uVar1;
  longlong lVar2;
  undefined4 uVar3;
  int iVar4;
  longlong lVar5;
  longlong lVar6;
  uint uVar7;
  longlong *plVar8;
  undefined4 auStackX_18 [4];
  undefined *puStack_10;
  
  puStack_10 = &UNK_180148d6c;
  lVar5 = FUN_180746640();
  lVar5 = -lVar5;
  *(ulonglong *)(&stack0x00001038 + lVar5) =
       _DAT_1808559e0 ^ (ulonglong)(&stack0xfffffffffffffff8 + lVar5);
  if (param_2 == 0) {
    uVar3 = 0;
  }
  else {
    *(undefined **)((longlong)&puStack_10 + lVar5) = &UNK_180148d8d;
    uVar3 = FUN_18014fb24();
  }
  uVar1 = *(undefined8 *)(param_1 + 0x40);
  *(undefined4 *)((longlong)auStackX_18 + lVar5 + 8) = 0;
  *(undefined4 *)((longlong)auStackX_18 + lVar5) = uVar3;
  *(undefined **)((longlong)&puStack_10 + lVar5) = &UNK_180148db3;
  iVar4 = FUN_180152d98(uVar1,&stack0x00000038 + lVar5,0x80,&stack0x00000028 + lVar5);
  if (iVar4 == 0) {
    *(undefined **)((longlong)&puStack_10 + lVar5) = &UNK_180148e07;
    iVar4 = GetLastError();
    if (iVar4 != 0x102) {
      *(undefined **)((longlong)&puStack_10 + lVar5) = &UNK_180148e14;
      uVar3 = GetLastError();
      *(undefined **)((longlong)&puStack_10 + lVar5) = &UNK_180148e22;
      FUN_180149034(uVar3,&UNK_1807c4868);
    }
  }
  else {
    uVar7 = 0;
    if (*(int *)(&stack0x00000028 + lVar5) != 0) {
      plVar8 = (longlong *)(&stack0x00000040 + lVar5);
      do {
        lVar2 = *plVar8;
        *(undefined8 *)(lVar2 + 0x28) = 0;
        lVar6 = lVar2 + -0x20;
        if (*(longlong *)(param_1 + 0x50) == 0) {
          *(longlong *)(lVar2 + 0x28) = lVar6;
        }
        else {
          *(undefined8 *)(lVar2 + 0x28) = *(undefined8 *)(*(longlong *)(param_1 + 0x50) + 0x48);
          *(longlong *)(*(longlong *)(param_1 + 0x50) + 0x48) = lVar6;
        }
        uVar7 = uVar7 + 1;
        plVar8 = plVar8 + 4;
        *(longlong *)(param_1 + 0x50) = lVar6;
      } while (uVar7 < *(uint *)(&stack0x00000028 + lVar5));
    }
  }
  *(undefined **)((longlong)&puStack_10 + lVar5) = &UNK_180148e32;
  FUN_180745b60(*(ulonglong *)(&stack0x00001038 + lVar5) ^
                (ulonglong)(&stack0xfffffffffffffff8 + lVar5));
  return;
}

