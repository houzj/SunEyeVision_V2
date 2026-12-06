
undefined8 *
FUN_180647bd0(undefined8 *param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  longlong lVar1;
  undefined8 uVar2;
  undefined4 uVar3;
  undefined8 uVar4;
  undefined1 auStack_28 [16];
  undefined8 uStack_18;
  undefined8 uStack_10;
  
  uVar4 = 0xfffffffffffffffe;
  uVar2 = 0;
  uVar3 = 0;
  lVar1 = __2_YAPEAX_K_Z(0x90);
  if (lVar1 != 0) {
    uStack_10 = 0xf;
    uStack_18 = 0;
    auStack_28[0] = 0;
    FUN_180577de0(auStack_28,&UNK_1807c913c,-(UNK_1807c913c != '\0') & 2,param_4,uVar3,uVar4);
    uVar2 = FUN_18063f220(lVar1);
  }
  *param_1 = uVar2;
  return param_1;
}

