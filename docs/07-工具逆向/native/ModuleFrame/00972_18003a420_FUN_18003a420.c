
undefined8 *
FUN_18003a420(undefined8 *param_1,longlong param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 uVar1;
  
  uVar1 = 0xfffffffffffffffe;
  FUN_180039320();
  *param_1 = YExcel::BOF::vftable;
  *(undefined2 *)(param_1 + 10) = *(undefined2 *)(param_2 + 0x50);
  *(undefined2 *)((longlong)param_1 + 0x52) = *(undefined2 *)(param_2 + 0x52);
  *(undefined2 *)((longlong)param_1 + 0x54) = *(undefined2 *)(param_2 + 0x54);
  *(undefined2 *)((longlong)param_1 + 0x56) = *(undefined2 *)(param_2 + 0x56);
  *(undefined4 *)(param_1 + 0xb) = *(undefined4 *)(param_2 + 0x58);
  *(undefined4 *)((longlong)param_1 + 0x5c) = *(undefined4 *)(param_2 + 0x5c);
  FUN_180039320(param_1 + 0xc,param_2 + 0x60,param_3,param_4,uVar1);
  param_1[0xc] = YExcel::Worksheet::Index::vftable;
  *(undefined4 *)(param_1 + 0x16) = *(undefined4 *)(param_2 + 0xb0);
  param_1[0x17] = *(undefined8 *)(param_2 + 0xb8);
  param_1[0x18] = *(undefined8 *)(param_2 + 0xc0);
  *(undefined4 *)(param_1 + 0x19) = *(undefined4 *)(param_2 + 200);
  FUN_1800321e0(param_1 + 0x1a,param_2 + 0xd0);
  FUN_180039320(param_1 + 0x1d,param_2 + 0xe8);
  param_1[0x1d] = YExcel::Worksheet::Dimensions::vftable;
  param_1[0x27] = *(undefined8 *)(param_2 + 0x138);
  param_1[0x28] = *(undefined8 *)(param_2 + 0x140);
  *(undefined2 *)(param_1 + 0x29) = *(undefined2 *)(param_2 + 0x148);
  *(undefined2 *)((longlong)param_1 + 0x14a) = *(undefined2 *)(param_2 + 0x14a);
  *(undefined2 *)((longlong)param_1 + 0x14c) = *(undefined2 *)(param_2 + 0x14c);
  FUN_18003a5d0(param_1 + 0x2a,param_2 + 0x150);
  FUN_180039320(param_1 + 0x2d,param_2 + 0x168);
  param_1[0x2d] = YExcel::Worksheet::Window2::vftable;
  *(undefined2 *)(param_1 + 0x37) = *(undefined2 *)(param_2 + 0x1b8);
  *(undefined2 *)((longlong)param_1 + 0x1ba) = *(undefined2 *)(param_2 + 0x1ba);
  *(undefined2 *)((longlong)param_1 + 0x1bc) = *(undefined2 *)(param_2 + 0x1bc);
  *(undefined2 *)((longlong)param_1 + 0x1be) = *(undefined2 *)(param_2 + 0x1be);
  *(undefined2 *)(param_1 + 0x38) = *(undefined2 *)(param_2 + 0x1c0);
  *(undefined2 *)((longlong)param_1 + 0x1c2) = *(undefined2 *)(param_2 + 0x1c2);
  *(undefined2 *)((longlong)param_1 + 0x1c4) = *(undefined2 *)(param_2 + 0x1c4);
  *(undefined4 *)(param_1 + 0x39) = *(undefined4 *)(param_2 + 0x1c8);
  FUN_180039320(param_1 + 0x3a,param_2 + 0x1d0);
  param_1[0x3a] = YExcel::YEOF::vftable;
  return param_1;
}

