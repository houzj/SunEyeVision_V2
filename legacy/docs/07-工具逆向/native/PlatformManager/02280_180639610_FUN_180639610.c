
void FUN_180639610(void)

{
  code *pcVar1;
  longlong lVar2;
  
  lVar2 = __2_YAPEAX_K_Z(0x110);
  if (lVar2 == 0) {
    __Xbad_alloc_std__YAXXZ();
    pcVar1 = (code *)swi(3);
    (*pcVar1)();
    return;
  }
  *(longlong *)lVar2 = lVar2;
  if ((longlong *)(lVar2 + 8) != (longlong *)0x0) {
    *(longlong *)(lVar2 + 8) = lVar2;
  }
  if ((longlong *)(lVar2 + 0x10) != (longlong *)0x0) {
    *(longlong *)(lVar2 + 0x10) = lVar2;
  }
  *(undefined2 *)(lVar2 + 0x18) = 0x101;
  return;
}

