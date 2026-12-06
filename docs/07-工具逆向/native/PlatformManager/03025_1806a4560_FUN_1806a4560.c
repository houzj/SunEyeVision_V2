
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806a4560(longlong param_1,undefined4 param_2)

{
  char cVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  undefined8 ***pppuVar4;
  undefined1 auStack_98 [32];
  undefined4 uStack_78;
  undefined4 uStack_70;
  undefined4 uStack_68;
  undefined4 uStack_60;
  undefined4 uStack_58;
  undefined8 uStack_48;
  undefined8 **appuStack_40 [2];
  ulonglong uStack_30;
  ulonglong uStack_28;
  ulonglong uStack_20;
  
  uStack_48 = 0xfffffffffffffffe;
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_98;
  *(undefined4 *)(param_1 + 0x48) = param_2;
  (**(code **)(*(longlong *)(param_1 + -0x218) + 0x100))
            ((longlong *)(param_1 + -0x218),appuStack_40);
  pppuVar4 = appuStack_40;
  if (0xf < uStack_28) {
    pppuVar4 = (undefined8 ***)appuStack_40[0];
  }
  if ((uRam000000018087957c & 1) == 0) {
    uRam000000018087957c = uRam000000018087957c | 1;
    FUN_1805d2e40();
    FUN_180745c88(&UNK_18075ec30);
  }
  uStack_78 = param_2;
  uVar2 = FUN_1805df1b0(0x180879580,*(undefined4 *)(param_1 + -0x78),pppuVar4,uStack_30 & 0xffffffff
                       );
  cVar1 = FUN_18057a5b0(2);
  if (cVar1 != '\0') {
    uVar3 = FUN_18057a310();
    uStack_68 = *(undefined4 *)(param_1 + 0x48);
    uStack_70 = *(undefined4 *)(param_1 + -0x78);
    uStack_78 = 0x195;
    uStack_60 = param_2;
    uStack_58 = uVar2;
    FUN_18057a4b0(uVar3,2,&UNK_1807eb790,&UNK_1807eb830);
  }
  if (0xf < uStack_28) {
    __3_YAXPEAX_Z(appuStack_40[0]);
  }
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_98);
  return;
}

