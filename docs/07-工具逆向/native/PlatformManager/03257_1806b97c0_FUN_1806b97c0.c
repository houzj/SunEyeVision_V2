
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806b97c0(undefined8 param_1,undefined8 param_2,undefined8 param_3,longlong *param_4)

{
  undefined8 *puVar1;
  char cVar2;
  int iVar3;
  longlong lVar4;
  undefined8 uVar5;
  undefined8 auStackX_8 [2];
  undefined4 auStackX_18 [2];
  longlong lStackX_20;
  undefined *puStack_30;
  
  puStack_30 = &UNK_1806b97d1;
  lVar4 = FUN_180746640();
  lVar4 = -lVar4;
  *(undefined8 *)((longlong)auStackX_8 + lVar4) = 0xfffffffffffffffe;
  *(ulonglong *)(&stack0x00002218 + lVar4) =
       _DAT_1808559e0 ^ (ulonglong)(&stack0xffffffffffffffd8 + lVar4);
  puVar1 = *(undefined8 **)(&stack0x00002278 + lVar4);
  *(undefined **)((longlong)&puStack_30 + lVar4) = &UNK_1806b980d;
  cVar2 = FUN_18057a5b0(2);
  if (cVar2 != '\0') {
    *(undefined **)((longlong)&puStack_30 + lVar4) = &UNK_1806b9816;
    uVar5 = FUN_18057a310();
    *(undefined4 *)(&stack0xfffffffffffffff8 + lVar4) = 0x56;
    *(undefined **)((longlong)&puStack_30 + lVar4) = &UNK_1806b9839;
    FUN_18057a4b0(uVar5,2,&UNK_1807ee018,&UNK_1807ee040);
  }
  *(undefined **)((longlong)&puStack_30 + lVar4) = &UNK_1806b984e;
  func_0x000180746610(&stack0x000011bc + lVar4,0,0x1050);
  *(undefined4 *)(&stack0x000011b8 + lVar4) = 1;
  *(undefined **)((longlong)&puStack_30 + lVar4) = &UNK_1806b9876;
  _snprintf(&stack0x000011bc + lVar4,0x104,&UNK_1807cb88c,param_3);
  *(undefined4 *)((longlong)auStackX_18 + lVar4) = 0;
  *(undefined **)((longlong)&puStack_30 + lVar4) = &UNK_1806b9890;
  func_0x000180746610((longlong)&lStackX_20 + lVar4,0,0x1190);
  if ((uRam00000001808793f0 & 1) == 0) {
    uRam00000001808793f0 = uRam00000001808793f0 | 1;
    *(undefined **)((longlong)&puStack_30 + lVar4) = &UNK_1806b98a8;
    FUN_18057a640();
    *(undefined **)((longlong)&puStack_30 + lVar4) = &UNK_1806b98b4;
    FUN_180745c88(&UNK_18075e4f0);
  }
  *(longlong *)(&stack0xfffffffffffffff8 + lVar4) = (longlong)auStackX_18 + lVar4;
  *(undefined **)((longlong)&puStack_30 + lVar4) = &UNK_1806b98d2;
  iVar3 = FUN_18057e440();
  if ((iVar3 == 0) && (*(longlong *)((longlong)&lStackX_20 + lVar4) != 0)) {
    *param_4 = *(longlong *)((longlong)&lStackX_20 + lVar4);
    *puVar1 = *(undefined8 *)(&stack0x00000028 + lVar4);
    *(undefined **)((longlong)&puStack_30 + lVar4) = &UNK_1806b98f5;
    cVar2 = FUN_18057a5b0(2);
    if (cVar2 != '\0') {
      *(undefined **)((longlong)&puStack_30 + lVar4) = &UNK_1806b98fe;
      uVar5 = FUN_18057a310();
      *(undefined4 *)(&stack0xfffffffffffffff8 + lVar4) = 100;
      *(undefined **)((longlong)&puStack_30 + lVar4) = &UNK_1806b991f;
      FUN_18057a4b0(uVar5,2,&UNK_1807edfb8,&UNK_1807ee040);
    }
  }
  else {
    *(undefined **)((longlong)&puStack_30 + lVar4) = &UNK_1806b992d;
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      *(undefined **)((longlong)&puStack_30 + lVar4) = &UNK_1806b9936;
      uVar5 = FUN_18057a310();
      *(int *)(&stack0x00000000 + lVar4) = iVar3;
      *(undefined4 *)(&stack0xfffffffffffffff8 + lVar4) = 0x5f;
      *(undefined **)((longlong)&puStack_30 + lVar4) = &UNK_1806b995d;
      FUN_18057a4b0(uVar5,4,&UNK_1807edfe0,&UNK_1807ee040);
    }
  }
  *(undefined **)((longlong)&puStack_30 + lVar4) = &UNK_1806b9972;
  FUN_180745b60(*(ulonglong *)(&stack0x00002218 + lVar4) ^
                (ulonglong)(&stack0xffffffffffffffd8 + lVar4));
  return;
}

