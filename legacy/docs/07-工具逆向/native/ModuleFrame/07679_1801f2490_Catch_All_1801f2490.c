
void Catch_All_1801f2490(void)

{
  int iVar1;
  
  iVar1 = _Mtx_unlock();
  if (iVar1 != 0) {
    std::_Throw_C_error(iVar1);
  }
                    /* WARNING: Subroutine does not return */
  _CxxThrowException((void *)0x0,(ThrowInfo *)0x0);
}

