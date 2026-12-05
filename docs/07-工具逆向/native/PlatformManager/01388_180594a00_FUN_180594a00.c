
undefined8 FUN_180594a00(undefined8 param_1,longlong *param_2)

{
  char cVar1;
  longlong *plVar2;
  
  plVar2 = *(longlong **)*param_2;
  if (plVar2 != (longlong *)*param_2) {
    do {
      if ((uRam000000018087957c & 1) == 0) {
        uRam000000018087957c = uRam000000018087957c | 1;
        FUN_1805d2e40();
        FUN_180745c88(&UNK_18075ec30);
      }
      cVar1 = FUN_1806982f0(0x1808f6a10,*(undefined4 *)((longlong)plVar2 + 0x24));
      if (cVar1 != '\0') {
        cVar1 = FUN_18057a5b0(4);
        if (cVar1 != '\0') {
          if ((uRam00000001808793b0 & 1) == 0) {
            uRam00000001808793b0 = uRam00000001808793b0 | 1;
            uRam0000000180879360 = 1;
            uRam0000000180879368 = 0;
            uRam0000000180879370 = 0;
            uRam0000000180879378 = 0;
            uRam0000000180879380 = 0;
            uRam0000000180879388 = 0;
            uRam0000000180879390 = 0;
            uRam0000000180879398 = 0;
            uRam00000001808793a0 = 0;
            FUN_180745c88(&UNK_18075e4e0);
          }
          FUN_18057a4b0(0x180879360,4,&UNK_1807cbe40,&UNK_1807cbe60,0xee,
                        *(undefined4 *)((longlong)plVar2 + 0x24));
        }
        return 0xe0000302;
      }
      plVar2 = (longlong *)*plVar2;
    } while (plVar2 != (longlong *)*param_2);
  }
  return 0;
}

