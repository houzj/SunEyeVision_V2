
/* Library Function - Single Match
    __raise_securityfailure
   
   Library: Visual Studio 2012 Release */

void __raise_securityfailure(EXCEPTION_POINTERS *param_1)

{
  DAT_1802b1f90 = IsDebuggerPresent();
  __crt_debugger_hook(1);
  __crtUnhandledException(param_1);
  if (DAT_1802b1f90 == 0) {
    __crt_debugger_hook(1);
  }
  __crtTerminateProcess(0xc0000409);
  return;
}

