
void FUN_1805a5920(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 uVar1;
  
  uVar1 = 0xfffffffffffffffe;
  if ((uRam000000018087957c & 1) == 0) {
    uRam000000018087957c = uRam000000018087957c | 1;
    FUN_1805d2e40();
    FUN_180745c88(&UNK_18075ec30);
  }
  FUN_1805ed5d0(0x180879580,*(undefined4 *)(param_1 + 0x158),*(undefined4 *)(param_1 + 0xe8),param_2
                ,param_3,param_4,uVar1);
  return;
}

