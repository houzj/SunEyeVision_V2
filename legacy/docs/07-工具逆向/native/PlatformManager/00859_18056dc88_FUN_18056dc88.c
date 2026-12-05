
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18056dc88(longlong param_1,undefined4 param_2)

{
  int iVar1;
  undefined4 uVar2;
  longlong lVar3;
  ulonglong uVar4;
  undefined1 uStack_20018;
  undefined1 auStack_20017 [131079];
  undefined *puStack_10;
  
  puStack_10 = &UNK_18056dca5;
  lVar3 = FUN_180746640();
  lVar3 = -lVar3;
  uVar4 = _DAT_1808559e0 ^ (ulonglong)(&stack0xfffffffffffffff8 + lVar3);
  *(undefined4 *)(&stack0x0000003c + lVar3) = param_2;
  *(undefined4 *)(&stack0x00000038 + lVar3) = 0;
  *(undefined2 *)(&stack0x00000048 + lVar3) = 0;
  *(undefined **)((longlong)&puStack_10 + lVar3) = &UNK_18056dcdd;
  func_0x000180746610(&stack0x0000004a + lVar3,0,0xbc);
  uStack_20018 = 0;
  *(undefined **)((longlong)&puStack_10 + lVar3) = &UNK_18056dcf2;
  func_0x000180746610(auStack_20017,0,0x1ffff);
  *(undefined4 *)(&stack0x00000040 + lVar3) = 0x3d;
  if (param_1 != 0) {
    *(undefined **)((longlong)&puStack_10 + lVar3) = &UNK_18056dd10;
    iVar1 = FUN_180086930(param_1,&stack0x00000048 + lVar3);
    if (((iVar1 == 0) && (*(short *)(&stack0x0000004a + lVar3) == 3)) &&
       (*(short *)(&stack0x00000048 + lVar3) == 4)) {
      *(undefined **)((longlong)&puStack_10 + lVar3) = &UNK_18056dd3b;
      func_0x0001800852fc(&uStack_20018);
      *(undefined **)((longlong)&puStack_10 + lVar3) = &UNK_18056dd51;
      FUN_180085310(&uStack_20018,0x100,&stack0x00000040 + lVar3,4);
      *(undefined **)((longlong)&puStack_10 + lVar3) = &UNK_18056dd67;
      FUN_180085310(&uStack_20018,0x301,&stack0x0000003c + lVar3,4);
      *(undefined **)((longlong)&puStack_10 + lVar3) = &UNK_18056dd80;
      FUN_180085310(&uStack_20018,0x300,&stack0x00000048 + lVar3,0xbe);
      *(undefined **)((longlong)&puStack_10 + lVar3) = &UNK_18056dd89;
      FUN_180085144(&uStack_20018);
      *(undefined **)((longlong)&puStack_10 + lVar3) = &UNK_18056dd96;
      uVar2 = func_0x00018056cd64(&stack0x00000048 + lVar3);
      *(undefined4 *)(&stack0x00000028 + lVar3) = uRam0000000180855980;
      *(undefined1 **)(&stack0x00000020 + lVar3) = &stack0x00000038 + lVar3;
      *(undefined4 *)(&stack0x00000018 + lVar3) = 0x20000;
      *(undefined **)((longlong)&puStack_10 + lVar3) = &UNK_18056ddc1;
      iVar1 = FUN_1802227f0(uVar2,&uStack_20018);
      if (iVar1 == 0) {
        *(undefined **)((longlong)&puStack_10 + lVar3) = &UNK_18056ddd8;
        FUN_180085374(&uStack_20018,0x102,&stack0x00000038 + lVar3);
      }
    }
  }
  *(undefined **)((longlong)&puStack_10 + lVar3) = &UNK_18056de02;
  FUN_180745b60(uVar4 ^ (ulonglong)(&stack0xfffffffffffffff8 + lVar3));
  return;
}

