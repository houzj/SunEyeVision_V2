
void FUN_18008d400(void)

{
  code *pcVar1;
  
  std::_Xout_of_range("invalid vector<T> subscript");
  pcVar1 = (code *)swi(3);
  (*pcVar1)();
  return;
}

